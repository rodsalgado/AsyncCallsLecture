namespace AsynchronousCallsLecture
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }

        public delegate double BinaryOperation(double a, double b);

        Calculator calculator = new Calculator();



        private async void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtX.Text, out double x) ||
                !double.TryParse(txtY.Text, out double y))
            {
                MessageBox.Show("Invalid inputs.");
                return;
            }

            //double x = Double.Parse(txtX.Text);
            //double y = Double.Parse(txtY.Text);

            BinaryOperation operation;

            //Invocation of "Add" using delegate
            operation = calculator.Add;
            double result = operation(x, y);
            MessageBox.Show("Result: " + result.ToString());

            //Outdated:

            //IAsyncResult asyncResult = operation.BeginInvoke(x, y, null, null);
            //result = operation.EndInvoke(asyncResult);

            //Current
            double asyncResult = await Task.Run(() => operation(x, y));

            MessageBox.Show("Async result: " + result.ToString());

            Task<double> delayedTask =
                Task.Run(async () =>
                {
                    await Task.Delay(3000);
                    return operation(x, y);
                });

            MessageBox.Show("Calculation started...");

            //Using Func
            // Choose the operation you want:
            Func<double, double, double> operation2 = calculator.Add;

            //Calling the operation, but will block the UI thread
            result = operation2(x, y);
            MessageBox.Show("Result: " + result);

            // Run the operation on a background thread and await the result
            asyncResult = await Task.Run(() => operation(x, y));
            MessageBox.Show("Async result from Func code: " + asyncResult);

            // Let UI stay responsive while task runs
            double delayedResult = await delayedTask;

            // This runs automatically when ready (on UI thread)
            MessageBox.Show("Delayed result: " + delayedResult);
        }

  


    }
}
