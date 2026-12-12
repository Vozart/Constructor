using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;
using Core.Content;
namespace Converter;

public class GridHelper
{
    private readonly SKPaint _lightGridPaint;
    private readonly SKPaint _darkGridPaint;
    public GridHelper()
    {
        _lightGridPaint = new SKPaint 
        { 
            Color = new SKColor(220, 220, 220), // это светло-серый
            StrokeWidth = 1, 
            Style = SKPaintStyle.Stroke,
            IsAntialias = true 
        };
        _darkGridPaint = new SKPaint 
        { 
            Color = new SKColor(180, 180, 180), // Темно-серый для осей/каждой 5-й клетки
            StrokeWidth = 1.5f, 
            Style = SKPaintStyle.Stroke,
            IsAntialias = true 
        };
    }
    /// <summary>
    /// Рисует клеточки.
    /// </summary>
    public void DrawAnswerGrid(SKCanvas canvas, float left, float startY, float textWidth, float cellSize = 12f)
    {
        // Общее количество клеток
        int squaresCount = 6;
        int cellsPerSquare = 5;
        int totalCells = squaresCount * cellsPerSquare;
        // правая граница
        float right = left + textWidth + 15f;         
        // высота сетки — это ровно один квадрат в 5 клеток
        float bottom = startY + cellsPerSquare * cellSize;
        // вертикальные линии
        for (int i = 0; i <= totalCells; i++)
        {
            float x = left + i * cellSize;
            // каждую 5-ю линию делаем жирной (границы квадратов)
            bool isBold = (i % cellsPerSquare == 0);
            canvas.DrawLine(x, startY, x, bottom, isBold ? _darkGridPaint : _lightGridPaint);
        }
        // горизонтальные линии
        for (int i = 0; i <= cellsPerSquare; i++)
        {
            float y = startY + i * cellSize;
            // верхнюю и нижнюю линии делаем жирными
            bool isBold = (i == 0 || i == cellsPerSquare);
            canvas.DrawLine(left, y, left + totalCells * cellSize, y, isBold ? _darkGridPaint : _lightGridPaint);
        }
    }
}
