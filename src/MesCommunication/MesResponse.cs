namespace solo_mes_report.MesCommunication
{
    /// <summary>
    /// MES服务器响应类
    /// 用于封装MES服务器返回的响应数据
    /// </summary>
    public class MesResponse
    {
        /// <summary>
        /// 响应状态
        /// SUCCESS: 成功
        /// FAILED: 失败
        /// ERROR: 错误
        /// </summary>
        public string? Status { get; set; }
        
        /// <summary>
        /// 响应消息
        /// </summary>
        public string? Message { get; set; }
        
        /// <summary>
        /// 响应数据
        /// </summary>
        public string? Data { get; set; }
        
        /// <summary>
        /// 错误代码
        /// </summary>
        public string? ErrorCode { get; set; }
    }
}