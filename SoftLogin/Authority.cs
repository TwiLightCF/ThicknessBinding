using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftLogin
{
    /// <summary>
    /// 权限分级
    /// </summary>
    public enum Authority
    {
        /// <summary>
        /// 操作员
        /// </summary>
        Operator,
        /// <summary>
        /// 工艺员
        /// </summary>
        Technologist,
        /// <summary>
        /// 管理员
        /// </summary>
        Administrator,
        /// <summary>
        /// 程序员
        /// </summary>
        Programmer
    }
}
