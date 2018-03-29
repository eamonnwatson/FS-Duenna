namespace EW.Duenna.Interfaces
{
    interface ITextBuilder
    {
        IExpectTextBuilder AddBatonData(Baton batondata);
    }

    interface IExpectTextBuilder
    {
        string Build();
    }
}
