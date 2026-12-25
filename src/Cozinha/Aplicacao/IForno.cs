namespace Cozinha.Aplicacao;

public interface IForno
{
    Task AssarAsync(string sabor);
}