class Program
{
    static void Main(string[] args)
    {
        FeeContext feeContext = new FeeContext(1);


        Console.WriteLine("My Fee : " + feeContext.GetFee());
    }
}

interface IFee
{
    public double GetFee();
}
class FlatFee : IFee
{
    public double GetFee()
    {
        return 2.5;
    }
}

class PercentageFee : IFee
{
    public double GetFee()
    {
        return 2.5 * 100;
    }
}

class FeeContext : IFee
{
    private IFee feeType { get; set; }
    public FeeContext(int feeType)
    {
       if(feeType==1)
        {
            this.feeType=new FlatFee();
        }
       else
        {
            this.feeType = new PercentageFee();
        }
    }
    public double GetFee()
    {
        return this.feeType.GetFee();
    }
}
