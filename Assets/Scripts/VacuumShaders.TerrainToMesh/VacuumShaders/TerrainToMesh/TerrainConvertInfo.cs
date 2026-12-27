using System;

namespace VacuumShaders.TerrainToMesh
{
	[Serializable]
	public class TerrainConvertInfo
	{
		public const int maxVertexCount = 65000;

		public int chunkCountHorizontal;

		public int chunkCountVertical;

		public int vertexCountHorizontal;

		public int vertexCountVertical;

		public bool generateUV;

		public bool generateUV2;

		public bool generateNormal;

		public bool generateTangent;

		public TerrainConvertInfo()
		{
			Reset();
		}

		public TerrainConvertInfo(TerrainConvertInfo _right)
		{
			chunkCountHorizontal = _right.chunkCountHorizontal;
			chunkCountVertical = _right.chunkCountVertical;
			vertexCountHorizontal = _right.vertexCountHorizontal;
			vertexCountVertical = _right.vertexCountVertical;
			generateUV = _right.generateUV;
			generateUV2 = _right.generateUV2;
			generateNormal = _right.generateNormal;
			generateTangent = _right.generateTangent;
		}

		public void Reset()
		{
			chunkCountHorizontal = 1;
			chunkCountVertical = 1;
			vertexCountHorizontal = 25;
			vertexCountVertical = 25;
			generateUV = true;
			generateUV2 = true;
			generateNormal = true;
			generateTangent = true;
		}

		public int GetChunkCount()
		{
			if (chunkCountHorizontal < 1)
			{
				chunkCountHorizontal = 1;
			}
			if (chunkCountVertical < 1)
			{
				chunkCountVertical = 1;
			}
			return chunkCountHorizontal * chunkCountVertical;
		}

		public int GetVertexCountPerChunk()
		{
			return vertexCountHorizontal * vertexCountVertical;
		}

		public int GetVertexCountTotal()
		{
			return GetChunkCount() * GetVertexCountPerChunk();
		}

		public int GetTriangleCountPerChunk()
		{
			return (vertexCountHorizontal - 1) * (vertexCountVertical - 1) * 2;
		}

		public int GetTriangleCountTotal()
		{
			return GetChunkCount() * GetTriangleCountPerChunk();
		}
	}
}
