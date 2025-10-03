namespace affari_tuoi_simulator;

public class Game {
    private static readonly int _rulesPacksListLength = SharedConstants.PacksList.Length;
    private readonly int[] _remainingPacks = new int[_rulesPacksListLength];
    private int _endPtr = _rulesPacksListLength -1;

    private readonly int[] _currentTotalNumberOfPacksPerColor = [_rulesPacksListLength/2, _rulesPacksListLength/2];
    private readonly Random _rng;
    private readonly double _percentageOfRedPacksNeeded;
    private readonly int _switchIsProposedWhenRemaining;

    public Game(Random rng, double percentageOfRedPacksNeeded, int switchIsProposedWhenRemaining) {
        Array.Copy(SharedConstants.PacksList, _remainingPacks, _rulesPacksListLength);
        _rng = rng;
        _percentageOfRedPacksNeeded = percentageOfRedPacksNeeded;
        _switchIsProposedWhenRemaining = switchIsProposedWhenRemaining;
    }

    private static ColorsEnum GetColor(int pack) {
        return pack <= _rulesPacksListLength/2 ? ColorsEnum.Blue : ColorsEnum.Red;
    }

    private double GetCurrentRedPercentage(int currentUserPack) {
        double inc = GetColor(currentUserPack) == ColorsEnum.Red ? 1 : 0;
        double num = _currentTotalNumberOfPacksPerColor[(int)ColorsEnum.Red] + inc;
        double den = _endPtr + 1 + 1; // +1 for the user pack, +1 cuz ptr
        return num/den;
    }

    private int ExtractPack() {

        int idx = _rng.Next(0, _endPtr+1);
        int pack = _remainingPacks[idx];
        _remainingPacks[idx] = _remainingPacks[_endPtr];
        _endPtr--;
        ColorsEnum color = GetColor(pack);
        _currentTotalNumberOfPacksPerColor[(int)color]--;
        
        return pack;
    }

    private void ProceedExtractingPacks(int stopWhenRemain) {
        
        int remainingToBurn = _endPtr + 1 - stopWhenRemain;

        while(remainingToBurn > 0) {
            ExtractPack();
            remainingToBurn--;
        }
    }

    private int SwitchAndContinue() {

        //the old one is burnt

        int newPack = ExtractPack();

        //all the others are burnt

        return newPack;        
    }

    private void Reset()
    {
        Array.Copy(SharedConstants.PacksList, _remainingPacks, _rulesPacksListLength);
        _endPtr = _rulesPacksListLength - 1;
        _currentTotalNumberOfPacksPerColor[0] = _rulesPacksListLength / 2;
        _currentTotalNumberOfPacksPerColor[1] = _rulesPacksListLength / 2;
    }


    public ResultEnum Play() {

        Reset();

        int userStartingPack = ExtractPack();
        ProceedExtractingPacks( _switchIsProposedWhenRemaining );

        double debugPercentage = GetCurrentRedPercentage(userStartingPack) * 100;
        if(debugPercentage < _percentageOfRedPacksNeeded) return ResultEnum.Discarded;

        int resultPack = SwitchAndContinue();

        
        ColorsEnum userColor = GetColor(userStartingPack);
        ColorsEnum resultColor = GetColor(resultPack);        
 
        if(resultColor == userColor) return ResultEnum.SameResult;
        else if(resultColor == ColorsEnum.Red) return ResultEnum.SwitchLeadToWinning;
        else return ResultEnum.SwitchLeadToLosing;
        
    }


   
}