// Bu kütüphaneyi, ondalık nokta (.) ve virgül (,) sorununu çözmek için ekledim.
using System.Globalization;

namespace HesapMakinesi
{
    public partial class MainPage : ContentPage
    {
        // --- DEĞİŞKENLER ---
        // currentInput: Ekranda görünen sayıyı metin olarak tutuyorum.
        // mathOperator: Kullanıcının bastığı işlemi (+, -, *, /) saklıyor.
        // firstNumber: İşlemdeki ilk sayıyı hafızada tutuyor. Soru işareti (?) null olabileceği anlamına geliyor.
        private string currentInput = "0";
        private string mathOperator = string.Empty;
        private double? firstNumber = null;

        public MainPage()
        {
            // Bu satır, XAML'deki arayüz ile bu C# kodunu birbirine bağlıyor. Olmazsa olmaz.
            InitializeComponent();
        }

        // Ekranda görünen sayıyı güncelleyen basit bir metot.
        private void UpdateDisplay() => ResultLabel.Text = currentInput;

        // Rakam butonlarına (0-9 ve .) basıldığında bu metot çalışır.
        private void OnNumberClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;
            var digit = button.Text;

            // Ekranda 0 varken başka rakam girilirse 0'ı siliyorum.
            if (currentInput == "0" && digit != ".") currentInput = digit;
            // Eğer zaten nokta varsa ikinci bir nokta eklemiyorum.
            else if (digit == "." && currentInput.Contains(".")) return;
            // Diğer durumlarda rakamı sayının sonuna ekliyorum.
            else currentInput += digit;

            UpdateDisplay();
        }

        // Operatör butonlarına (+, -, *, /) basıldığında çalışır.
        private void OnOperatorClicked(object sender, EventArgs e)
        {
            // Zincirleme işlem (5 * 2 + gibi) varsa önce önceki işlemi yapar.
            if (firstNumber.HasValue) Calculate();

            var button = sender as Button;
            if (button == null) return;

            // Ekrandaki sayıyı ilk sayı olarak hafızaya alıyorum.
            firstNumber = Convert.ToDouble(currentInput, CultureInfo.InvariantCulture);
            // Hangi operatöre basıldığını kaydediyorum.
            mathOperator = button.Text;
            // Yeni sayı girişi için ekranı sıfırlıyorum.
            currentInput = "0";
        }

        // Eşittir (=) butonuna basıldığında çalışır.
        private void OnEqualsClicked(object sender, EventArgs e)
        {
            Calculate();
            // İşlem bittiği için operatörü ve ilk sayıyı hafızadan siliyorum.
            mathOperator = string.Empty;
            firstNumber = null;
        }

        // Temizle (C) butonuna basıldığında her şeyi sıfırlar.
        private void OnClearClicked(object sender, EventArgs e)
        {
            currentInput = "0";
            firstNumber = null;
            mathOperator = string.Empty;
            UpdateDisplay();
        }

        // Geri Sil butonuna basıldığında sayının son rakamını siler.
        private void OnBackspaceClicked(object sender, EventArgs e)
        {
            currentInput = currentInput.Length > 1 ? currentInput.Substring(0, currentInput.Length - 1) : "0";
            UpdateDisplay();
        }

        // Bu metot, projenin en önemli kısmı, yani hesaplamanın yapıldığı yer.
        private void Calculate()
        {
            if (!firstNumber.HasValue || string.IsNullOrEmpty(mathOperator)) return;

            // ÖNEMLİ DÜZELTME: CultureInfo.InvariantCulture kullandım. Çünkü Türkçe'de ondalık sayılar virgülle,
            // programlamada ise noktayla yazılıyor. Bu kod sayesinde uygulama, '2.5' gibi bir sayıyı
            // '25' olarak değil, doğru bir şekilde ondalık sayı olarak algılıyor.
            double secondNumber = Convert.ToDouble(currentInput, CultureInfo.InvariantCulture);
            double result = 0;

            // switch-case yapısı ile hangi operatöre basıldıysa o işlemi yapıyorum.
            switch (mathOperator)
            {
                case "+": result = firstNumber.Value + secondNumber; break;
                case "−": result = firstNumber.Value - secondNumber; break;
                case "×": result = firstNumber.Value * secondNumber; break;
                case "÷":
                    // Hocamın istediği gibi sıfıra bölme hatasını burada kontrol ediyorum.
                    if (secondNumber == 0)
                    {
                        DisplayAlert("Hata", "Sıfıra bölme hatası!", "Tamam");
                        OnClearClicked(this, null); // Hata sonrası hesap makinesini temizliyorum.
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