string seed = "mqgvswdt";
ulong start = 1243 + 100000000000000;
// ulong start = 1243;
int length = 16;

int stepsNeeded = 1;
ulong strlen = (ulong)seed.Length;
for(;strlen < start + (ulong)length; stepsNeeded++)
    strlen += (ulong)stepsNeeded;

Console.WriteLine($"Steps needed: {stepsNeeded}\tLength: {strlen}");
for(int step = 1; seed.Length < 2*stepsNeeded; step++)
    seed += new string([.. seed[(step-1)..(2*step-1)].Reverse()]);

string endPart = new([.. seed[(stepsNeeded-1)..(2*stepsNeeded-1)].Reverse()]);
var password = endPart.Substring(endPart.Length+(int)(start-strlen), length);
Console.WriteLine($"Password: {password}");