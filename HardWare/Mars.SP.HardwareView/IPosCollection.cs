using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// 非泛型接口，作为 PosCollection<T> 的通用契约，便于 UI 强类型调用（无需反射）
    /// </summary>
    public interface IPosCollection
    {
        IEnumerable<PosData> AxisListAsPosData { get; }

        /// <summary>
        /// 将集合移动到包含单个 Z 轴的到位策略（如 AxisPosCollection 提供实现）
        /// </summary>
        bool MoveToContainSingleZAxis();
        bool MoveToContainSingleZAxis(double vel, double acc, double zVelRate, bool isMoveBeforeCheck);

        void RefreshAxisPos();

        event Func<bool> ProMoveCheckEvent;
    }
}
