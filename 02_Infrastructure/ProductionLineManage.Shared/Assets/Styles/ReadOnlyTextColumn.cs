using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace ProductionLineManage.Shared.Assets.Styles
{
    /// <summary>
    /// DataGrid的自定义列，在编辑模式下内容只读
    /// </summary>
    public class ReadOnlyTextColumn : DataGridBoundColumn
    {
        protected override FrameworkElement GenerateEditingElement(DataGridCell cell, object dataItem)
        {
            var textBox = new TextBox()
            {
                IsReadOnly = true,
                BorderThickness = new Thickness(0),
                Background = System.Windows.Media.Brushes.White,
            };

            if (this.Binding != null)
            {
                var binding = (Binding)this.Binding; // 如果 Binding 是 Binding 类型
                BindingOperations.SetBinding(textBox, TextBox.TextProperty, this.Binding);
            }

            return textBox;
        }

        protected override FrameworkElement GenerateElement(DataGridCell cell, object dataItem)
        {
            var textBlock = new TextBlock();
            // 关键：把列上定义的 Binding 应用到 TextBlock.Text
            if (this.Binding != null)
            {
                var binding = (Binding)this.Binding; // 如果 Binding 是 Binding 类型
                BindingOperations.SetBinding(textBlock, TextBlock.TextProperty, this.Binding);
            }

            return textBlock;

        }
    }
}
