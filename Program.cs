using System.ComponentModel.DataAnnotations;

namespace affari_tuoi_simulator;

public static class Program
{
    public static async Task Main(string[] args)
    {
        double percentageOfRedPacksNeeded = SharedConstants.PercentageOfRedPacksNeeded;
        int switchIsProposedWhenRemaining = SharedConstants.SwitchIsProposedWhenRemaining;
        int neededGames = SharedConstants.NeededGames;


        if(args.Length > 0) {
            percentageOfRedPacksNeeded = double.Parse(args[0]);
            if(percentageOfRedPacksNeeded < 0 || percentageOfRedPacksNeeded > 100) throw new ValidationException("Invalid percentage of red packs needed.");
        }
        if(args.Length > 1) {
            switchIsProposedWhenRemaining = int.Parse(args[1]);
            if(switchIsProposedWhenRemaining < 0 || switchIsProposedWhenRemaining > SharedConstants.PacksList.Length) throw new ValidationException("Invalid switch is proposed when remaining.");
        }
        if(args.Length > 2) {
            neededGames = int.Parse(args[2]);
            if(neededGames <= 0) throw new ValidationException("Invalid number of games.");
        }

        long effectivePlayedGames = 0;
        long sameResult = 0;
        long switchLeadToWinning = 0;
        long switchLeadToLosing = 0;
        long completedGames = 0;

        var startTime = DateTime.Now;
        Console.WriteLine($"Starting simulation of {neededGames:N0} games...\n");

        int numThreads = Environment.ProcessorCount;
        long gamesPerThread = neededGames / numThreads;

        var cts = new CancellationTokenSource();
        var progressTask = Task.Run(async () =>
        {
            while (!cts.Token.IsCancellationRequested)
            {
                await Task.Delay(500, cts.Token);
                long completed = Interlocked.Read(ref completedGames);
                double percentage = (completed * 100.0) / neededGames;
                var elapsed = DateTime.Now - startTime;
                long gamesPerSec = elapsed.TotalSeconds > 0 ? (long)(completed / elapsed.TotalSeconds) : 0;
                
                Console.Write($"\rProgress: {percentage:F2}% ({completed:N0}/{neededGames:N0}) - {gamesPerSec:N0} games/sec");
            }
        }, cts.Token);

        Parallel.For(0, numThreads, threadIdx =>
        {
            long localEffective = 0;
            long localSame = 0;
            long localWin = 0;
            long localLose = 0;

            Random rng = new(Guid.NewGuid().GetHashCode());            
            Game game = new(rng, percentageOfRedPacksNeeded, switchIsProposedWhenRemaining);

            long gamesToPlay = gamesPerThread;
            if (threadIdx == numThreads - 1)
            {
                gamesToPlay += neededGames % numThreads;
            }

            long i = 0;
            while(i < gamesToPlay)
            {
                ResultEnum result = game.Play();
                
                if (result == ResultEnum.Discarded) continue;
                
                localEffective++;
                
                if (result == ResultEnum.SameResult) localSame++;
                else if (result == ResultEnum.SwitchLeadToWinning) localWin++;
                else if (result == ResultEnum.SwitchLeadToLosing) localLose++;

                i++;
                Interlocked.Increment(ref completedGames);
            }


            Interlocked.Add(ref effectivePlayedGames, localEffective);
            Interlocked.Add(ref sameResult, localSame);
            Interlocked.Add(ref switchLeadToWinning, localWin);
            Interlocked.Add(ref switchLeadToLosing, localLose);
        });

        cts.Cancel();
        try { await progressTask; } catch (OperationCanceledException) { }
        Console.WriteLine();

        var elapsed = DateTime.Now - startTime;

        Console.WriteLine($"\n=== Results (Red% >= {percentageOfRedPacksNeeded}%, Switch proposed with {switchIsProposedWhenRemaining} packs remaining) ===");
        Console.WriteLine($"Time elapsed:    {elapsed.TotalSeconds:F2}s");
        Console.WriteLine($"Games/second:    {effectivePlayedGames / elapsed.TotalSeconds:N0}");
        Console.WriteLine($"\nEffective games: {effectivePlayedGames:N0}");
        Console.WriteLine($"Same result:     {sameResult,12:N0} ({sameResult * 100.0 / effectivePlayedGames:F3}%)");
        Console.WriteLine($"Switch → Win:    {switchLeadToWinning,12:N0} ({switchLeadToWinning * 100.0 / effectivePlayedGames:F3}%)");
        Console.WriteLine($"Switch → Lose:   {switchLeadToLosing,12:N0} ({switchLeadToLosing * 100.0 / effectivePlayedGames:F3}%)");
        
        double advantage = (switchLeadToWinning - switchLeadToLosing) * 100.0 / effectivePlayedGames;
        Console.WriteLine($"\nSwitch advantage: {advantage:F3}%");
    }
}