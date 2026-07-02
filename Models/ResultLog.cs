using Spectre.Console.Rendering;

namespace NewMagicDesk.Models
{
    /// <summary>
    /// Classifica o resultado de um comando para fins de exibição no console.
    /// </summary>
    public enum ResultCode
    {
        /// <summary>Sucesso, exibido em verde.</summary>
        Ok,

        /// <summary>Sucesso, mas sem necessidade de destaque visual (nenhuma cor aplicada).</summary>
        HideOk,

        /// <summary>Falha, exibido em vermelho.</summary>
        Fail,

        /// <summary>Resultado informativo neutro (ex: listagens), exibido em Gray100.</summary>
        Result
    }

    /// <summary>
    /// Representa o resultado de um comando executado pela aplicação.
    /// <para>
    /// Um comando retorna ou uma <see cref="Message"/> textual (exibida conforme o
    /// <see cref="Code"/>), ou um <see cref="Renderable"/> (ex: uma tabela do Spectre.Console),
    /// que assume o fluxo de tela cheia no modo interativo.
    /// </para>
    /// </summary>
    public class ResultLog
    {
        public ResultCode Code { get; init; }
        public string Message { get; init; } = string.Empty;

        /// <summary>
        /// Conteúdo renderizável (tabela, etc.) exibido em tela cheia. Quando definido,
        /// tem prioridade sobre <see cref="Message"/> na exibição.
        /// </summary>
        public IRenderable? Renderable { get; init; }

        /// <summary>
        /// Se verdadeiro, a espera por tecla após exibir o resultado usa a animação
        /// de banner em gradiente (usado pelo dashboard) em vez do prompt estático "...".
        /// </summary>
        public bool AnimateIdle { get; init; }

        public static ResultLog Ok(string message) => new() { Code = ResultCode.Ok, Message = message };

        public static ResultLog HideOk(string message) => new() { Code = ResultCode.HideOk, Message = message };

        public static ResultLog Fail(string message) => new() { Code = ResultCode.Fail, Message = message };

        public static ResultLog Result(string message) => new() { Code = ResultCode.Result, Message = message };

        public static ResultLog Table(IRenderable renderable, bool animateIdle = false) =>
            new() { Code = ResultCode.Result, Renderable = renderable, AnimateIdle = animateIdle };
    }
}
