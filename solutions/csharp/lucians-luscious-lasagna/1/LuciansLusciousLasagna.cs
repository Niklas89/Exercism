class Lasagna
{
    public int ExpectedMinutesInOven() => 40;

    public int RemainingMinutesInOven(int minutesAlreadyInOven) => ExpectedMinutesInOven() - minutesAlreadyInOven;

    public int PreparationTimeInMinutes(int numberOfLayers) => numberOfLayers * 2;

    public int ElapsedTimeInMinutes(int numberOfLayers, int minutesAlreadyInOven) => PreparationTimeInMinutes(numberOfLayers) + minutesAlreadyInOven;
}
