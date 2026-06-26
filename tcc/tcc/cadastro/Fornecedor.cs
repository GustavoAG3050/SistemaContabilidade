using tcc.Services;

namespace tcc.cadastro
{
    public sealed class Fornecedor
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string TipoCompra { get; private set; } = string.Empty;
        public string Cnpj { get; private set; } = string.Empty;
        public string Endereco { get; private set; } = string.Empty;
        public string Telefone { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public bool IsAtivo { get; private set; } = true;

        public Fornecedor() { }

        public Fornecedor(string tipoCompra, string cnpj, string endereco, string telefone, string email)
        {
            TipoCompra = CatalogoFornecedorService.NormalizarCategoria(tipoCompra);
            Cnpj = LimparCnpj(cnpj);
            Endereco = endereco;
            Telefone = telefone;
            Email = email;
            IsAtivo = true;
            Validar();
        }

        public void Atualizar(string tipoCompra, string cnpj, string endereco, string telefone, string email)
        {
            TipoCompra = CatalogoFornecedorService.NormalizarCategoria(tipoCompra);
            Cnpj = LimparCnpj(cnpj);
            Endereco = endereco;
            Telefone = telefone;
            Email = email;
            Validar();
        }

        public void Desativar()
        {
            IsAtivo = false;
        }

        /// <summary>
        /// Remove caracteres especiais do CNPJ, mantendo apenas dígitos
        /// </summary>
        private static string LimparCnpj(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                return string.Empty;
            return System.Text.RegularExpressions.Regex.Replace(cnpj, @"\D", "");
        }

        public void Validar()
        {
            if (!CatalogoFornecedorService.IsCategoriaValida(TipoCompra))
                throw new ArgumentException("A categoria deve ser Comida ou Bebida.");

            if (string.IsNullOrWhiteSpace(Cnpj) || Cnpj.Length != 14)
                throw new ArgumentException("O CNPJ deve conter 14 dígitos válidos.");

            if (string.IsNullOrWhiteSpace(Endereco))
                throw new ArgumentException("O endereço é obrigatório.");

            if (string.IsNullOrWhiteSpace(Telefone))
                throw new ArgumentException("O telefone é obrigatório.");

            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
                throw new ArgumentException("O e-mail é obrigatório e deve ser válido.");
        }
    }
}
