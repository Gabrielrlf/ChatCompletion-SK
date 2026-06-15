namespace SemanticKernel.Infrastructure.Rag.Knowledge;

public static class PluginKnowledge
{
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Documents { get; } =
        new Dictionary<string, IReadOnlyList<string>>
        {
            ["Weather"] =
            [
                "São Paulo tem clima subtropical de altitude. Entre outubro e março chove com mais frequência. A temperatura média anual fica entre 19°C e 25°C.",
                "Rio de Janeiro é conhecido por verões quentes e úmidos, com temperaturas frequentemente acima de 30°C entre dezembro e março.",
                "Curitiba é mais fria que outras capitais do Brasil. O inverno pode registrar mínimas próximas de 0°C e chuvas ao longo do ano.",
                "Tokyo tem quatro estações bem definidas. O verão é quente e úmido, enquanto o inverno é seco e frio, com possibilidade de neve ocasional.",
                "New York tem invernos rigorosos com neve e verões quentes. A primavera e o outono são as estações mais agradáveis para visitar.",
                "Para planejar passeios ao ar livre, combine a temperatura atual com a condição do céu e a chance de chuva nas próximas horas.",
            ],
            ["Time"] =
            [
                "São Paulo, Rio de Janeiro e Brasília usam o fuso UTC-3 (Horário de Brasília). O Brasil não adota horário de verão desde 2019.",
                "Tokyo opera no fuso UTC+9 e não utiliza horário de verão. A diferença para o horário de Brasília é normalmente de 12 horas.",
                "New York alterna entre UTC-5 (EST) no inverno e UTC-4 (EDT) no verão, por causa do daylight saving time dos Estados Unidos.",
                "Londres usa UTC+0 no inverno (GMT) e UTC+1 no verão (BST). Paris segue o horário da Europa Central com ajuste sazonal.",
                "Para reuniões internacionais, confirme sempre o fuso horário local e se a data cruza a meia-noite em algum dos países envolvidos.",
                "Horário comercial típico no Brasil: 9h às 18h. Em Tokyo, o expediente costuma começar mais cedo, por volta das 8h30.",
            ],
            ["Calculator"] =
            [
                "A operação add (soma) combina dois números. Exemplo: 10 add 5 resulta em 15.",
                "A operação subtract (subtração) remove o segundo número do primeiro. Exemplo: 10 subtract 3 resulta em 7.",
                "A operação multiply (multiplicação) repete a adição. Exemplo: 6 multiply 4 resulta em 24.",
                "A operação divide (divisão) distribui um valor em partes iguais. Divisão por zero é inválida em matemática.",
                "Percentuais podem ser calculados com multiplicação e divisão. Exemplo: 20% de 150 = (150 multiply 20) divide 100.",
                "Para médias aritméticas, some os valores com add e divida pela quantidade de termos usando divide.",
            ],
            ["Products"] =
            [
                "Notebook Pro: Intel i7, 16GB RAM, SSD 512GB, tela 15.6 polegadas. Garantia de 12 meses. Ideal para desenvolvimento e edição.",
                "Mouse Wireless: sensor óptico 1600 DPI, bateria recarregável com autonomia de até 30 dias. Compatível com Windows, macOS e Linux.",
                "Teclado Mecânico: switches blue, retroiluminação RGB, layout ABNT2. Indicado para digitação intensa e jogos casuais.",
                "Monitor 27\": resolução QHD 2560x1440, painel IPS, 75Hz, entradas HDMI e DisplayPort. Boa opção para home office.",
                "Frete grátis para compras acima de R$ 299. Prazo médio de entrega: 3 a 7 dias úteis para capitais.",
                "Política de trocas: até 7 dias para devolução por arrependimento e 30 dias para defeito de fabricação com nota fiscal.",
            ],
        };
}
