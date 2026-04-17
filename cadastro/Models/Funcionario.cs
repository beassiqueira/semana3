namespace myapi.cadastro;

public class Funcionario
{
    private string? nome;
    private string? cargo;
    private string? departamento;
    
    public string? Nome
    {
        get { return nome; }
        set { nome = value; }
    }
    
    public string? Cargo
    {
        get { return cargo; }
        set { cargo = value; }
    }
    
    public string? Departamento
    {
        get { return departamento; }
        set { departamento = value; }
    }
}
