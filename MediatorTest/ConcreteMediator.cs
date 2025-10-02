
using MediatorTest.Components;

namespace MediatorTest
{
    public class ConcreteMediator : IMediator
    {
        private Button _button;
        private TextBox _textBox;

        public ConcreteMediator(Button button, TextBox textBox)
        {
            _button = button;
            _button.SetMediator(this);
            _textBox = textBox;
            _textBox.SetMediator(this);
        }

        public void Notify(object sender, string eventCode)
        {
            if (eventCode == "ButtonClicked")
            {
                _textBox.DisplayText("Button was clicked!");
            }
        }
    }

}
