namespace GiftOfTheGivers.Tests
{
    internal class ApplicationDbContext
    {
        private object options;

        public ApplicationDbContext(object options)
        {
            this.options = options;
        }

        public object Incidents { get; internal set; }
    }
}