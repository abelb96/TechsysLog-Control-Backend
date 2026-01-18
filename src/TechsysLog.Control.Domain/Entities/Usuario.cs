using TechsysLog.Control.Domain.Enums;

namespace TechsysLog.Control.Domain.Entities;

public class Usuario
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Email { get; private set; }
    public string SenhaHash { get; private set; }
    public ERoleUsuario Role { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? AtualizadoEm { get; private set; }
    public bool Ativo { get; private set; }

    protected Usuario() { }

    public Usuario(string nome, string email, string senha, ERoleUsuario role)
    {
        Id = Guid.NewGuid();
        Nome = nome ?? throw new ArgumentNullException(nameof(nome));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        SenhaHash = senha ?? throw new ArgumentNullException(nameof(senha));
        Role = role;
        CriadoEm = DateTime.UtcNow;
        Ativo = true;
    }

    public void AtualizarSenha(string novaSenhaHash)
    {
        SenhaHash = novaSenhaHash ?? throw new ArgumentNullException(nameof(novaSenhaHash));
        AtualizadoEm = DateTime.UtcNow;
    }

    public void AtualizarNome(string nome)
    {
        Nome = nome ?? throw new ArgumentNullException(nameof(nome));
        AtualizadoEm = DateTime.UtcNow;
    }

    public void Desativar()
    {
        Ativo = false;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void Ativar()
    {
        Ativo = true;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void AdicionarSenhaHash(string senhaHash)
    {
        this.SenhaHash = senhaHash;
    }
}
