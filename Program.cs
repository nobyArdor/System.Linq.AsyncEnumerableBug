using System;
using System.Linq;

string [] strings = ["test", "value", "param"];
int[] numbers = [1, 2, 3];
var combine = strings.Zip(numbers, (s, n) => s + n).ToArray();
Console.WriteLine(combine);
