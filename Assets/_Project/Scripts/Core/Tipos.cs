namespace JogoDasSilabas
{
    // Sem nada do Unity: este arquivo também entra no teste automático (Tools/testes).

    /// <summary>As brincadeiras da casa de cada letra (GDD v2, seção 3): 7 de português + 2 de Libras.</summary>
    public enum Atividade
    {
        Conhecer = 0,
        Tracar = 1,
        CacaSom = 2,
        Estoura = 3,
        Junta = 4,
        Leitura = 5,
        Ditado = 6,
        // versões em Libras (só aparecem para crianças com Lingua Surdo ou AprendeLibras)
        Sinal = 7,   // "Qual é o sinal?": vê o sinal do intérprete e acha a palavra/figura
        Maos = 8,    // "Mãos que soletram": alfabeto manual (datilologia) ↔ letras e palavras
    }

    /// <summary>Os jogos de sílabas.</summary>
    public enum Modo
    {
        Completar = 0,
        Montar = 1,
        PegaSilaba = 2,
        Memoria = 3,
        Roleta = 4,
    }
}
