namespace CalculadoraForms
{
    public partial class Form1 : Form
    {
        private decimal resultadoespec { get; set; }
        private decimal valorespec { get; set; }
        private operacao OperacaoSelecionadaespec { get; set; }

        private OperacoesEspeciais operacoesEspeciais = new OperacoesEspeciais();
        private decimal resultado { get; set; }
        private decimal valor { get; set; }
        private operacao OperacaoSelecionada { get; set; }
        private enum operacao
        {
            adicao,
            subtracao,
            multiplicacao,
            divisao
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "0";
        }
        private void btn1_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "1";
        }
        private void btn2_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "2";
        }
        private void btn3_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "3";
        }
        private void btn4_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "4";
        }
        private void btn5_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "5";
        }
        private void btn6_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "6";
        }
        private void btn7_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "7";
        }
        private void btn8_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "8";
        }
        private void btn9_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "9";
        }
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtResultado.Text = "";
            lblOperacao.Text = "";
        }
        private void btnDivisao_Click(object sender, EventArgs e)
        {
            OperacaoSelecionada = operacao.divisao;
            valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            lblOperacao.Text = "/";
        }
        private void btnMultiplicacao_Click(object sender, EventArgs e)
        {
            OperacaoSelecionada = operacao.multiplicacao;
            valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            lblOperacao.Text = "*";
        }
        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            OperacaoSelecionada = operacao.subtracao;
            valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            lblOperacao.Text = "-";
        }
        private void btnAdicao_Click(object sender, EventArgs e)
        {
            OperacaoSelecionada = operacao.adicao;
            valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            lblOperacao.Text = "+";
        }
        private void btnIgual_Click(object sender, EventArgs e)
        {
            switch (OperacaoSelecionada)
            {
                case operacao.adicao:
                    resultado = valor + Convert.ToDecimal(txtResultado.Text);
                    break;
                case operacao.subtracao:
                    resultado = valor - Convert.ToDecimal(txtResultado.Text);
                    break;
                case operacao.multiplicacao:
                    resultado = valor * Convert.ToDecimal(txtResultado.Text);
                    break;
                case operacao.divisao:
                    resultado = valor / Convert.ToDecimal(txtResultado.Text);
                    break;
            }
            txtResultado.Text = resultado.ToString();
        }
        private void btnVirgula_Click(object sender, EventArgs e)
        {
            if (!txtResultado.Text.Contains(","))
                txtResultado.Text += ",";
        }

        private void txtResultado_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnSeno_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "") return;
            double numeroespec = Convert.ToDouble(txtResultado.Text.Replace(",", "."));
            double resultadoespec = operacoesEspeciais.CalcularSeno(numeroespec);
            txtResultado.Text = resultadoespec.ToString("F4");
        }

        private void btnCosseno_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "") return;
            double numeroespec = Convert.ToDouble(txtResultado.Text.Replace(",", "."));
            double resultadoespec = operacoesEspeciais.CalcularCosseno(numeroespec);
            txtResultado.Text = resultadoespec.ToString("F4");
        }

        private void btnTangente_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "") return;
            double numeroespec = Convert.ToDouble(txtResultado.Text.Replace(",", "."));
            double resultadoespec = operacoesEspeciais.CalcularTangente(numeroespec);
            txtResultado.Text = resultadoespec.ToString("F4");
        }
        private void btnFatorial_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "") return;
            int numeroespec = Convert.ToInt32(txtResultado.Text.Replace(",", "."));
            long resultadoespec = operacoesEspeciais.CalcularFatorial(numeroespec);
            txtResultado.Text = resultadoespec.ToString();
        }
        private void btnBinario_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "") return;
            int numeroespec = Convert.ToInt32(txtResultado.Text.Replace(",", "."));
            string resultadoespec = operacoesEspeciais.CalcularBinario(numeroespec);
            txtResultado.Text = resultadoespec;
        }
    }
}
