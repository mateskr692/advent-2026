var sequance = "roygbv";
sequance += sequance;
var program = "ryoogvrrgrygvryorrvvyvrogrovvvvvooooggyoorvyrygvyyooggrroororyrorrryooyyvvrovgvyogyvvrvoyorvvrygoryorogoyoyvoogrrrrgyrrorogrovorvoorvoooyggoyrrorovgorgvyyrooyrovyvgggyyooggorrrooorryvyyororrryovrooyrorvooogvyvorygvryyyrrygyrvorogrogorooogvyvyoryvvvryyrvoovvoyrrgrryyyoorrooyoryovoogryvoyrrorgyvoyvoogovoyvroooyyrooyyrrooooryyyvoyryorrgrrrryrrroorgrorryyrovorvgroogogovvovoyogyoyvyvrovgyyovyoogorovovorrogyorrogrvryrvogvyyrgvgrrvgvggoyryrovyroovrroyorgooovroyvgggrrvvvrggorvygogovygrrgogroyygooooyvvggyovorgyovrryrgrrroooyrggovroroorrooyrororrvgogoogyrgoovyrorogroovovoogorgyyyrvooyrgrogooyrvgrvyvrvorogoroogyrroyvrovyoyvyoryorvooorgorvgroryoorvgogyvogrovvovoyovooyoovroyyorrorrrrororvrorrrvoooooyyrrrrvrvrrgrvroovgvrovgooyvoororoovgrvyrgrgryyyvvvrovyoooogroooyvoorrygryrvrrvgvvvryrgorgrooogoyoyoovvyrogygyrvrvrygorogroovovorvyoovgrvgogovryvoogoyogovvrogorroorvyrrvggggogyvvyvvoorrorrvooovyvogggggyyroorgoovrvrvorrryvoooyrrgorovyrvgyyooyrooyrvgvyyyrorvvoryroryrgooooororyyroooyoryryrroyoryyg";

Rearrange();
Solve();

void Solve()
{
    var position = sequance[0];
    var distance = 0;

    foreach (var next in program)
    {
        distance += getDistance(position, next);
        position = next;
    }

    Console.WriteLine($"distance: {distance}");
    Console.WriteLine($"rearranged: {program}");
}

int getDistance(char current, char next)
{
    var i = sequance.IndexOf(current) + 1;
    return sequance[i..].IndexOf(next) + 1;
}

void Rearrange()
{
    var position = sequance[0];
    var rearranged = "";

    var moves = program.GroupBy(x => x).Select(x => new Move { Key = x.Key, Count = x.Count() }).ToList();
    while (moves.Any())
    {
        var best = moves.MaxBy(x => getDistance(position, x.Key));
        position = best!.Key;
        rearranged += new string(best.Key, best.Count);
        moves.Remove(best);
    }
    program = rearranged;
}


class Move
{
    public char Key { get; set; }
    public int Count { get; set; }
};