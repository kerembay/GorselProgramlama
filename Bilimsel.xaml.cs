using System.Globalization;

namespace HesapMakinesi
{
    public partial class Bilimsel : ContentPage
    {
        
        private string currentInput = "0";
        private string mathOperator = string.Empty;
        private double? firstNumber = null;

        public Bilimsel()
        {
            InitializeComponent();
        }

        // (π) butonuna tıkladığında olacak işlemler için bir metod
        private void OnPiClicked(object sender, EventArgs e)
        {
            currentInput = Math.PI.ToString(CultureInfo.InvariantCulture);
            UpdateDisplay();//Sonuç ekranını güncelleyecek
        }

        // Bilimsel fonksiyonlar 
        private void OnScientificFunctionClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            // Hangi butona basıldığını metninden anlıyorum.
            string function = button.Text;
            double number = Convert.ToDouble(currentInput, CultureInfo.InvariantCulture);
            double result = 0;

            // switch-case ile basılan butona göre doğru hesaplamayı yapıyorum.
            switch (function)
            {
                case "√":
                    if (number < 0) { DisplayAlert("Hata", "Negatif sayının kökü alınamaz.", "Tamam"); return; }
                    result = Math.Sqrt(number);
                    break;
                case "x²":
                    result = Math.Pow(number, 2);
                    break;
                case "log":
                    if (number <= 0) { DisplayAlert("Hata", "Sayı pozitif olmalıdır.", "Tamam"); return; }
                    result = Math.Log10(number);
                    break;

                //C # trigonometrik hesaplamalarda radyan aldığı için, kullanıcının girdiği sayıyı radyana çevirip,metoda yolluyorum
                case "sin":
                    result = Math.Sin(number * (Math.PI / 180.0));
                    break;
                case "cos":
                    result = Math.Cos(number * (Math.PI / 180.0));
                    break;
                case "tan":
                    result = Math.Tan(number * (Math.PI / 180.0));
                    break;

                // Cotanjant C#'da hazır olmadığı için 1/tanjant formülüyle kendim ekledim.
                // Tanjant 0 ise tanımsız olacağı için hata kontrolü ekledim.
                case "cot":
                    double tanValue = Math.Tan(number * (Math.PI / 180.0));
                    if (Math.Abs(tanValue) < 1E-10) 
                    {
                        DisplayAlert("Hata", "Tanımsız sonuç (sıfıra bölme).", "Tamam");
                        return;
                    }
                    result = 1 / tanValue;
                    break;
            }
            // Sonucu ekrana yazdırıyorum.
            currentInput = result.ToString(CultureInfo.InvariantCulture);
            UpdateDisplay();
        }

        
        //Sonuç ekranını güncelleyen metod
        private void UpdateDisplay() => ResultLabel.Text = currentInput;

        private void OnNumberClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;
            var digit = button.Text;
            if (currentInput == "0" && digit != ".") currentInput = digit;
            else if (digit == "." && currentInput.Contains(".")) return;
            else currentInput += digit;
            UpdateDisplay();
        }
        //operatörlerden birine tıklanıldığında
        private void OnOperatorClicked(object sender, EventArgs e)
        {
            if (firstNumber.HasValue) Calculate();
            var button = sender as Button;
            if (button == null) return;
            firstNumber = Convert.ToDouble(currentInput, CultureInfo.InvariantCulture);
            mathOperator = button.Text;
            currentInput = "0";
        }
        //eşittir işaretine tıklanıldığında
        private void OnEqualsClicked(object sender, EventArgs e)
        {
            Calculate();
            mathOperator = string.Empty;
            firstNumber = null;
        }
        //temizleme işaretine tıklanıldığında
        private void OnClearClicked(object sender, EventArgs e)
        {
            currentInput = "0";
            firstNumber = null;
            mathOperator = string.Empty;
            UpdateDisplay();
        }
        //son basılan hatalı sayıyı silme
        private void OnBackspaceClicked(object sender, EventArgs e)
        {
            currentInput = currentInput.Length > 1 ? currentInput.Substring(0, currentInput.Length - 1) : "0";
            UpdateDisplay();
        }

        private void Calculate()
        {
            if (!firstNumber.HasValue || string.IsNullOrEmpty(mathOperator)) return;
            double secondNumber = Convert.ToDouble(currentInput, CultureInfo.InvariantCulture);
            double result = 0;
            switch (mathOperator)
            {
                case "+": result = firstNumber.Value + secondNumber; break;
                case "−": result = firstNumber.Value - secondNumber; break;
                case "×": result = firstNumber.Value * secondNumber; break;
                case "÷":
                    if (secondNumber == 0)
                    {
                        DisplayAlert("Hata", "Sıfıra bölünemez", "Tamam");
                        OnClearClicked(this, null);
                        return;
                    }
                    result = firstNumber.Value / secondNumber;
                    break;
            }
            currentInput = result.ToString(CultureInfo.InvariantCulture);
            UpdateDisplay();
        }
    }
}