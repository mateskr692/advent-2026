Parser.ParseText();
var matrix = Matrix.Build();

matrix.SwapVariableToLastColumn("X");
matrix.Reduce();
matrix.Save("reduced.txt");