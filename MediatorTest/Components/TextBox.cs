
namespace MediatorTest.Components
{
    public class TextBox
    {
        private IMediator? _mediator;

        public void SetMediator(IMediator mediator)
        {
            _mediator = mediator;
        }

        public void DisplayText(string text)
        {
            Console.WriteLine(text);
        }
    }
}
