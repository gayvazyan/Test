namespace AutoMapperTest.Models
{
    public class ModelDesct : IModelDesct
    {
        public int? TestIntDest { get; set; }
    }

    public interface IModelDesct
    {
        public int? TestIntDest { get; set; }
    }
}
