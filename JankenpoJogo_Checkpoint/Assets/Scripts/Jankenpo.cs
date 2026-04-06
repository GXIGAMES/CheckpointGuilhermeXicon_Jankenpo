using UnityEngine;

public class Jankenpo : MonoBehaviour
{
    int jogadorPontos = 0;
    int pcPontos = 0;

    bool podeJogar = true;

    void Start()
    {
        Debug.Log("Jogo Jankenpo começou");
        Debug.Log("Aperte 1 = Pedra | 2 = Papel | 3 = Tesoura");
    }

    void Update()
    {
        if (jogadorPontos >= 3 || pcPontos >= 3)
        {
            return;
        }

        if (podeJogar)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                Jogar(1);
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                Jogar(2);
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                Jogar(3);
            }
        }
    }

    void Jogar(int jogador)
    {
        podeJogar = false;

        int pc = Random.Range(1, 4);

        string escolhaJogador = "";
        string escolhaPC = "";

        if (jogador == 1) escolhaJogador = "Pedra";
        if (jogador == 2) escolhaJogador = "Papel";
        if (jogador == 3) escolhaJogador = "Tesoura";

        if (pc == 1) escolhaPC = "Pedra";
        if (pc == 2) escolhaPC = "Papel";
        if (pc == 3) escolhaPC = "Tesoura";

        Debug.Log("Jogador: " + escolhaJogador);
        Debug.Log("PC: " + escolhaPC);

        if (jogador == pc)
        {
            Debug.Log("Empate");
        }
        else if (jogador == 1 && pc == 3)
        {
            Debug.Log("Jogador ganhou (Pedra vence Tesoura)");
            jogadorPontos++;
        }
        else if (jogador == 2 && pc == 1)
        {
            Debug.Log("Jogador ganhou (Papel vence Pedra)");
            jogadorPontos++;
        }
        else if (jogador == 3 && pc == 2)
        {
            Debug.Log("Jogador ganhou (Tesoura vence Papel)");
            jogadorPontos++;
        }
        else
        {
            Debug.Log("PC ganhou");
            pcPontos++;
        }

        Debug.Log("Placar: " + jogadorPontos + " x " + pcPontos);
        Debug.Log("------------------");

        if (jogadorPontos == 3)
        {
            Debug.Log("Jogador venceu o jogo!");
        }
        if (pcPontos == 3)
        {
            Debug.Log("PC venceu o jogo!");
        }

        podeJogar = true;
    }
}