using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush
{
    class Program
    {
        static void Main(string[] args)
        {
            #region 1.订单数据出库接口

            //每天01:15分仅执行一次/全量数据每100条进行推送  用于对接外部系统与云策预测补货系统之间订单数据的传输与交互
            OrderBase.OrderDataReceive();

            #endregion

            #region 2.在库库存接入接口

            //每天01:15分仅执行一次/全量数据每100条进行推送  用于对接外部系统与云策预测补货系统之间在库库存数量的传输与交互
            //OrderBase.OnhandInventoryReceive();

            #endregion

            #region 3.在途库存接入接口

            //每天01:15分仅执行一次/全量数据每100条进行推送  用于对接外部系统与云策预测补货系统之间在途库存数量的传输与交
            //OrderBase.IntransitInventoryReceive();

            #endregion

            #region 4.在库库存接入接口 补传

            //按需执行
            //OrderBase.OnhandInventoryReceiveReUpload();

            #endregion
        }
    }
}
