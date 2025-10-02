using MediatorTest.Components;
using MediatorTest;



var button = new Button();

var textBox = new TextBox();

var mediator = new ConcreteMediator(button, textBox);

button.Click(); // Выведет: "Button was clicked!"

