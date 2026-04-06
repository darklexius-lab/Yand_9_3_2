string InTxt = Console.ReadLine();


long n = long.Parse(InTxt);



long minDiff = long.MaxValue;
double sqrt = Math.Sqrt(n);
sqrt = Math.Ceiling(sqrt);
long maxRow = Convert.ToInt64(sqrt);
maxRow = maxRow * 2;

for (long i = 1; i <= maxRow+1; i++)
{
    long fullRows = n / i;
    long OutOfDiv = n % i;



    if (OutOfDiv == 0 || Math.Abs(2 * OutOfDiv - i) <= 1|| Math.Abs(2 * OutOfDiv - fullRows)<=1)
    {
        long StringsL = fullRows;
        long RowsL = i;
        if (OutOfDiv > 0&& Math.Abs(2 * OutOfDiv - i) <= 1)
        {
            StringsL += 1;
        }

        if (OutOfDiv > 0 && Math.Abs(2 * OutOfDiv - fullRows) <= 1&&!(Math.Abs(2 * OutOfDiv - i) <= 1))
        {
            RowsL += 1;
        }

        long currentDiff = Math.Abs(RowsL - StringsL);

        if (currentDiff < minDiff)
        {
            minDiff = currentDiff;
        }


        if (minDiff == 0) break;
    }
}

Console.WriteLine(minDiff);