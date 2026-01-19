using System;
using System.IO;
using System.Xml.Linq;

namespace solo_mes_report.MesCommunication
{
    /// <summary>
    /// WSDL管理器类，负责WSDL文件的管理和解析
    /// </summary>
    public class WSDLManager
    {
        /// <summary>
        /// 测试环境WSDL路径
        /// </summary>
        public string TestWSDLPath { get; set; }
        
        /// <summary>
        /// 生产环境WSDL路径
        /// </summary>
        public string ProductionWSDLPath { get; set; }
        
        /// <summary>
        /// 是否使用生产环境
        /// </summary>
        public bool UseProduction { get; set; }
        
        /// <summary>
        /// 当前使用的WSDL路径
        /// </summary>
        public string CurrentWSDLPath => UseProduction ? ProductionWSDLPath : TestWSDLPath;
        
        /// <summary>
        /// WSDL文档
        /// </summary>
        private XDocument? _wsdlDocument;
        
        /// <summary>
        /// WSDL命名空间
        /// </summary>
        private static readonly XNamespace WSDL_NAMESPACE = "http://schemas.xmlsoap.org/wsdl/";
        
        /// <summary>
        /// SOAP命名空间
        /// </summary>
        private static readonly XNamespace SOAP_NAMESPACE = "http://schemas.xmlsoap.org/wsdl/soap/";
        
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="testWSDLPath">测试环境WSDL路径</param>
        /// <param name="productionWSDLPath">生产环境WSDL路径</param>
        /// <param name="useProduction">是否使用生产环境</param>
        public WSDLManager(string testWSDLPath, string productionWSDLPath, bool useProduction = false)
        {
            TestWSDLPath = testWSDLPath;
            ProductionWSDLPath = productionWSDLPath;
            UseProduction = useProduction;
            
            // 加载WSDL
            LoadWSDL();
        }
        
        /// <summary>
        /// 加载WSDL文件
        /// </summary>
        public void LoadWSDL()
        {
            if (!File.Exists(CurrentWSDLPath))
            {
                throw new FileNotFoundException($"WSDL文件不存在: {CurrentWSDLPath}");
            }
            
            _wsdlDocument = XDocument.Load(CurrentWSDLPath);
        }
        
        /// <summary>
        /// 切换WSDL环境
        /// </summary>
        /// <param name="useProduction">是否使用生产环境</param>
        public void SwitchEnvironment(bool useProduction)
        {
            UseProduction = useProduction;
            LoadWSDL();
        }
        
        /// <summary>
        /// 获取服务端点URL
        /// </summary>
        /// <returns>服务端点URL</returns>
        public string GetServiceUrl()
        {
            if (_wsdlDocument == null)
            {
                LoadWSDL();
            }
            
            // 从WSDL中提取服务URL
            // 查找service/binding/port/soap:address元素的location属性
            var serviceElement = _wsdlDocument!.Root?.Element(WSDL_NAMESPACE + "service");
            if (serviceElement == null)
            {
                throw new InvalidOperationException("WSDL中未找到service元素");
            }
            
            // 获取第一个port元素
            var portElement = serviceElement.Element(WSDL_NAMESPACE + "port");
            if (portElement == null)
            {
                throw new InvalidOperationException("WSDL中未找到port元素");
            }
            
            // 获取soap:address元素
            var soapAddressElement = portElement.Element(SOAP_NAMESPACE + "address");
            if (soapAddressElement == null)
            {
                throw new InvalidOperationException("WSDL中未找到soap:address元素");
            }
            
            // 获取location属性
            var locationAttribute = soapAddressElement.Attribute("location");
            if (locationAttribute == null)
            {
                throw new InvalidOperationException("soap:address元素中未找到location属性");
            }
            
            return locationAttribute.Value;
        }
        
        /// <summary>
        /// 获取服务命名空间
        /// </summary>
        /// <returns>服务命名空间</returns>
        public string GetServiceNamespace()
        {
            if (_wsdlDocument == null)
            {
                LoadWSDL();
            }
            
            // 获取WSDL根元素的targetNamespace属性
            return _wsdlDocument!.Root?.Attribute("targetNamespace")?.Value ?? "http://service.cim.mes.com/";
        }
        
        /// <summary>
        /// 验证WSDL文件是否有效
        /// </summary>
        /// <returns>是否有效</returns>
        public bool IsWSDLValid()
        {
            try
            {
                if (!File.Exists(CurrentWSDLPath))
                {
                    return false;
                }
                
                // 尝试加载WSDL文件
                XDocument.Load(CurrentWSDLPath);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}