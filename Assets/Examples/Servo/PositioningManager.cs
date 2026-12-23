using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PositioningManager : MonoBehaviour
{
    [System.Serializable]
    public class Position
    {
        public int x, y, z;

        private PositionUIDisplayer _uiData;

        public PositionUIDisplayer GetUIData => _uiData;

        //생성자
        public Position(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        //데이터와 연계된 UI를 연결
        public void ConnectUI(PositionUIDisplayer uiData)
        {
            this._uiData = uiData;
        }
    }

    public PositionUIDisplayer origin;      //원본 UI 디스플레이어
    public List<Position> positionList = new List<Position>();  //포지션 데이터를 담는 리스트
    public ServoAmp xAxis, yAxis, zAxis;


    //추가 버튼을 눌러 데이터를 추가할 때(저장 필요)
    public void AddData()
    {
        AddData(xAxis.GetCurrentPulse, yAxis.GetCurrentPulse, zAxis.GetCurrentPulse, true);
    }

    //데이터를 추가해 리스트에 담고 UI와 연결
    public void AddData(int x,  int y,  int z, bool needSave = false)
    {
        Position pos = new Position(x,y,z);
        positionList.Add(pos);

        //GameObject ui = Instantiate<GameObject>(origin, transform);
        //PositionUIDisplayer uiData = ui.GetComponent<PositionUIDisplayer>();
        PositionUIDisplayer uiData = Instantiate(origin, transform);
        uiData.Initialize(positionList.Count, x, y, z);
        pos.ConnectUI(uiData);

        if(needSave)
        {
            //저장하기
            SaveData();
        }
    }

    public void RemoveData(PositionUIDisplayer uiData)
    {
        //삭제해야 하는 UI와 연결된 데이터를 찾는다.
        Position pos = positionList.Find((x) => x.GetUIData == uiData);
        
        //삭제 데이터를 찾았으면 지우고.
        if(pos != null)
        {
            positionList.Remove(pos);
        }

        //바뀐 리스트 순서에 맞게 UI 아이디 수정.
        for (int i = 0; i < positionList.Count; i++)
        {
            positionList[i].GetUIData.ChangeIndex(i + 1);
        }

        SaveData();
    }

    //바뀐 데이터 저장.
    private void SaveData()
    {
        string path = Path.Combine(Application.dataPath, "PositionData.csv");
        string[] csvDatas = new string[positionList.Count + 1];
        csvDatas[0] = "Position ID, Axis X, Axis Y, Axis Z";
        for (int i = 0; i < positionList.Count; i++)
        {
            csvDatas[i + 1] = i.ToString() + ','
                + positionList[i].x.ToString() + ','
                + positionList[i].y.ToString() + ','
                + positionList[i].z.ToString();
        }

        //해당 파일 경로에 저장하기
        File.WriteAllLines(path, csvDatas);
    }

    //데이터 불러오기
    private void LoadData()
    {
        string path = Path.Combine(Application.dataPath, "PositionData.csv");
        if(!File.Exists(path))
        {
            Debug.LogError("파일이 존재하지 않아 불러올 수 없습니다!!");
            return;
        }

        string[] csvDatas = File.ReadAllLines(path);
        if(csvDatas.Length > 1)
        {
            //기존 데이터에 연결된 UI데이터들을 삭제함.
            foreach(var pos in positionList)
            {
                pos.GetUIData.Delete(false);
            }

            //기존 데이터 완전 삭제.
            positionList.Clear();

            //파일 기준으로 데이터 재구성
            for (int i = 1; i < csvDatas.Length; i++)
            {
                //','기준으로 문자열을 쪼개서 분류시켜야 함.
                string[] datas = csvDatas[i].Split(',');
                AddData(int.Parse(datas[1]), int.Parse(datas[2]), int.Parse(datas[3]));
            }
        }
        else
        {
            Debug.LogWarning("파일 안에 데이터가 들어있지 않아 불러오기를 취소합니다.");
        }
    }

    private void Start()
    {
        LoadData();
    }
}
