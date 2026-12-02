using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;

namespace Converter.Pdf
{
    /// <summary>
    /// Класс для обработки недостатка места на странице
    /// </summary>
    public class ThePdfOutOfLimitLogic
    {
        public SKDocument Document { get; }
        public SKCanvas Canvas { get; private set; }
        public float Y { get; set; }   
        private readonly float _width_of_page;
        private readonly float _height_of_page;
        private readonly float _margin;

        public ThePdfOutOfLimitLogic(SKDocument document, float width, float height, float margin)
        {
            Document = document;
            _width_of_page = width;
            _height_of_page = height;
            _margin = margin;
            StartNewPage();
        }
        public void StartNewPage()
        {
            if (Canvas != null) Document.EndPage();
            Canvas = Document.BeginPage(_width_of_page, _height_of_page);
            Canvas.Clear(SKColors.White);
            Y = _margin;
        }
        public bool IsPageFull(float height_of_task)
        {
            return Y + height_of_task > _height_of_page - _margin;
        }
    }
}