using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myLibrary
{
    using System;

    namespace Construction
    {
        /// <summary>
        /// Класс для расчета строительных материалов
        /// </summary>
        public class Builder
        {
            /// <summary>
            /// Рассчитывает количество рулонов обоев для оклейки комнаты
            /// </summary>
            /// <param name="roomWidth">Ширина комнаты (м)</param>
            /// <param name="roomLength">Длина комнаты (м)</param>
            /// <param name="roomHeight">Высота комнаты (м)</param>
            /// <param name="windowWidth">Ширина окна (м)</param>
            /// <param name="windowHeight">Высота окна (м)</param>
            /// <param name="doorWidth">Ширина дверного проёма (м)</param>
            /// <param name="doorHeight">Высота дверного проёма (м)</param>
            /// <param name="rollWidth">Ширина рулона обоев (0.5 или 1 м)</param>
            /// <returns>Количество рулонов обоев</returns>
            public int PasteWallpaper(double roomWidth, double roomLength, double roomHeight,
                                      double windowWidth, double windowHeight,
                                      double doorWidth, double doorHeight,
                                      double rollWidth)
            {
                // Проверка допустимых значений ширины рулона
                if (rollWidth != 0.5 && rollWidth != 1.0)
                {
                    throw new ArgumentException("Ширина рулона должна быть 0.5 м или 1 м", nameof(rollWidth));
                }

                // Расчет периметра комнаты
                double perimeter = 2 * (roomWidth + roomLength);

                // Расчет площади всех стен
                double wallsArea = perimeter * roomHeight;

                // Вычитаем площадь окна и двери
                double windowArea = windowWidth * windowHeight;
                double doorArea = doorWidth * doorHeight;
                double totalArea = wallsArea - windowArea - doorArea;

                // Расчет количества полос от одного рулона (длина рулона 10.5 м)
                int stripsPerRoll = (int)(10.5 / roomHeight);

                if (stripsPerRoll == 0)
                {
                    stripsPerRoll = 1; // Минимум одна полоса
                }

                // Расчет необходимого количества полос
                double stripsNeeded = Math.Ceiling(perimeter / rollWidth);

                // Расчет количества рулонов
                int rollsNeeded = (int)Math.Ceiling(stripsNeeded / stripsPerRoll);

                return rollsNeeded;
            }

            /// <summary>
            /// Рассчитывает количество метров линолеума для покрытия пола
            /// </summary>
            /// <param name="roomWidth">Ширина комнаты (м)</param>
            /// <param name="roomLength">Длина комнаты (м)</param>
            /// <param name="linoleumWidth">Ширина рулона линолеума (2, 2.5, 3 или 3.5 м)</param>
            /// <returns>Количество метров линолеума</returns>
            public double LayLinoleum(double roomWidth, double roomLength, double linoleumWidth)
            {
                // Проверка допустимых значений ширины линолеума
                double[] allowedWidths = { 2.0, 2.5, 3.0, 3.5 };
                bool isValidWidth = false;
                foreach (double width in allowedWidths)
                {
                    if (Math.Abs(linoleumWidth - width) < 0.01)
                    {
                        isValidWidth = true;
                        break;
                    }
                }

                if (!isValidWidth)
                {
                    throw new ArgumentException("Ширина линолеума должна быть 2, 2.5, 3 или 3.5 м", nameof(linoleumWidth));
                }

                // Расчет количества полос линолеума по ширине комнаты
                double stripsNeeded = Math.Ceiling(roomWidth / linoleumWidth);

                // Расчет общей длины линолеума
                double totalLength = stripsNeeded * roomLength;

                return totalLength;
            }

            /// <summary>
            /// Рассчитывает количество банок краски для покраски потолка
            /// </summary>
            /// <param name="roomWidth">Ширина комнаты (м)</param>
            /// <param name="roomLength">Длина комнаты (м)</param>
            /// <param name="paintConsumption">Расход краски на 1 м² (л/м²)</param>
            /// <param name="canVolume">Объем банки краски (л)</param>
            /// <returns>Количество банок краски</returns>
            public int CeilingPainting(double roomWidth, double roomLength, double paintConsumption, double canVolume)
            {
                if (paintConsumption <= 0)
                {
                    throw new ArgumentException("Расход краски должен быть больше 0", nameof(paintConsumption));
                }

                if (canVolume <= 0)
                {
                    throw new ArgumentException("Объем банки должен быть больше 0", nameof(canVolume));
                }

                // Расчет площади потолка
                double ceilingArea = roomWidth * roomLength;

                // Расчет необходимого объема краски
                double paintVolumeNeeded = ceilingArea * paintConsumption;

                // Расчет количества банок
                int cansNeeded = (int)Math.Ceiling(paintVolumeNeeded / canVolume);

                return cansNeeded;
            }
        }
    }
}
