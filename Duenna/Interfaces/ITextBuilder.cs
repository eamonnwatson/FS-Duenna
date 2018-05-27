namespace EW.Duenna.Interfaces
{
    public interface ITextBuilder
    {
        IExpectTextBuilder AddBatonData(Baton batondata);
    }

    public interface IExpectTextBuilder
    {
        string Build();
    }
}
