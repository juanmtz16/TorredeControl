using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Services.Carriers
{
    public class Chunck
    {
        public IEnumerable<List<T>> BuildChunks<T>(List<T> fullList, int batchSize)
        {
            return BuildChunksWithIteration(fullList, batchSize);
            //return BuildChunksWithIteration(fullList, batchSize);
        }

        private IEnumerable<List<T>> BuildChunksWithIteration<T>(List<T> fullList, int batchSize)
        {
            var chunkedList = new List<List<T>>();
            var temporary = new List<T>();
            for (int i = 0; i < fullList.Count; i++)
            {
                var e = fullList[i];
                if (temporary.Count < batchSize)
                {
                    temporary.Add(e);
                }
                else
                {
                    chunkedList.Add(temporary);
                    temporary = new List<T>() { e };
                }

                if (i == fullList.Count - 1)
                {
                    chunkedList.Add(temporary);
                }
            }

            return chunkedList;
        }

        public IEnumerable<List<T>> BuildChunksByWeight<T>(List<T> fullList, int weightLimit)
        {
            var chunkedList = new List<List<T>>();
            var temporary = new List<T>();
            decimal sumOfWeight = 0;


            for (int i = 0; i < fullList.Count; i++)
            {
                var e = fullList[i];

                System.Type type = e.GetType();
                var prod_weight = type.GetProperty("Weight").GetValue(e, null);
                var prod_supplyQtt = type.GetProperty("SuppliedQtty").GetValue(e, null);

                if (sumOfWeight + ((decimal)prod_weight * (int)prod_supplyQtt) < weightLimit)
                {

                    temporary.Add(e);
                    sumOfWeight += ((decimal)prod_weight * (int)prod_supplyQtt);
                }
                else
                {
                    chunkedList.Add(temporary);
                    temporary = new List<T>() { e };
                    sumOfWeight = 0;
                }

                if (i == fullList.Count - 1)
                {
                    chunkedList.Add(temporary);
                }
            }

            return chunkedList;

        }

    }

}