namespace RpcGen;

internal enum WhitespaceType
{
    [KeywordValue(" ")]
    Ws,

    [KeywordValue("\r")]
    Cr,

    [KeywordValue("\n")]
    Lf,

    [KeywordValue("\t")]
    Tab,
}
