using System;

class No
{
    public int Valor { get; set; }
    public No? ProximoNo { get; set; }

    public No(int valor)
    {
        Valor = valor;
        ProximoNo = null;
    }
}

class Lista
{
    private No? _primeiroNo;
    private int _quantidade;

    public void Inserir(int valor)
    {
        Inserir(valor, _quantidade);
    }

    public void Inserir(int valor, int posicao)
    {
        No novoNo = new No(valor);
        
        if (posicao <= 0 || _primeiroNo == null)
        {
            novoNo.ProximoNo = _primeiroNo;
            _primeiroNo = novoNo;
        }
        else
        {
            if (posicao > _quantidade) posicao = _quantidade;
            
            No? noAnterior = null;
            No? noAtual = _primeiroNo;
            for (int i = 0; i < posicao; i++)
            {
                noAnterior = noAtual;
                noAtual = noAtual!.ProximoNo;
            }
            
            noAnterior!.ProximoNo = novoNo;
            novoNo.ProximoNo = noAtual;
        }
        _quantidade++;
    }

    public int ObterPosicao(int valor)
    {
        No? noAtual = _primeiroNo;
        for (int posicao = 0; posicao < _quantidade && noAtual != null; posicao++)
        {
            if (noAtual.Valor == valor)
                return posicao;
            noAtual = noAtual.ProximoNo;
        }
        return -1;
    }

    public void Remover(int posicao)
    {
        if (posicao < 0 || posicao >= _quantidade || _primeiroNo == null)
            return;

        if (posicao == 0)
        {
            _primeiroNo = _primeiroNo.ProximoNo;
        }
        else
        {
            No? noAnterior = null;
            No? noAtual = _primeiroNo;
            for (int i = 0; i < posicao; i++)
            {
                noAnterior = noAtual;
                noAtual = noAtual!.ProximoNo;
            }
            noAnterior!.ProximoNo = noAtual!.ProximoNo;
        }
        _quantidade--;
    }

    public int ObterQuantidade()
    {
        return _quantidade;
    }

    public void Mostrar()
    {
        if (_primeiroNo == null)
        {
            Console.WriteLine("Lista vazia");
            return;
        }

        No? noAtual = _primeiroNo;
        while (noAtual != null)
        {
            Console.Write(noAtual.Valor);
            if (noAtual.ProximoNo != null) Console.Write(", ");
            noAtual = noAtual.ProximoNo;
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Lista lista = new Lista();

        Console.WriteLine("=== Inserção no Final ===");
        lista.Inserir(10);
        lista.Inserir(20);
        lista.Inserir(30);
        lista.Mostrar(); 

        
        Console.WriteLine("\n=== Inserção em Posições ===");
        lista.Inserir(5, 0);  
        lista.Inserir(15, 2); 
        lista.Inserir(35, 5); 
        lista.Inserir(99, 10); 
        lista.Mostrar();
        
        Console.WriteLine("\n=== Busca por Posição ===");
        Console.WriteLine("Posição do 15: " + lista.ObterPosicao(15)); 
        Console.WriteLine("Posição do 99: " + lista.ObterPosicao(99)); 
        Console.WriteLine("Posição do 100: " + lista.ObterPosicao(100)); 

        Console.WriteLine("\n=== Remoção por Posição ===");
        lista.Remover(0); 
        lista.Remover(2); 
        lista.Remover(4); 
        lista.Remover(10); 
        lista.Mostrar(); 

        Console.WriteLine("\n=== Contagem de Elementos ===");
        Console.WriteLine("Quantidade: " + lista.ObterQuantidade()); 

        Console.WriteLine("\n=== Esvaziando a Lista ===");
        lista.Remover(0);
        lista.Remover(0);
        lista.Remover(0);
        lista.Remover(0);
        lista.Mostrar();
        Console.WriteLine("Quantidade: " + lista.ObterQuantidade()); 
}
    }