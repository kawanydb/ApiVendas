using ApiVendas.Enums;

namespace ApiVendas.Models
{
    public class PedidosModel
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; } // FK para Usuario
        public string EnderecoEntrega { get; set; }
        public StatusPedido Status { get; set; }
        public string MetodoPagamento { get; set; }

        // Relacionamento
        public UsuariosModel Usuario { get; set; }
        public ICollection<PedidosProdutosModel> PedidosProdutos { get; set; }
    }
}
