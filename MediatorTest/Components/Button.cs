
namespace MediatorTest.Components
{
    public class Button
    {
        private IMediator? _mediator;

        public void SetMediator(IMediator mediator)
        {
            _mediator = mediator;
        }

        public void Click()
        {
            _mediator?.Notify(this, "ButtonClicked");
        }
    }
}
