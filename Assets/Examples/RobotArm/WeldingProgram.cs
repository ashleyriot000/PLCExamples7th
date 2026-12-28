using UnityEngine;

public class WeldingProgram : OfflineProgram
{
    public override void Home()
    {
        this.AccelTime = 1f;
        this.Speed(200f, 60f, 30f);
        this.MoveJ(waypoints[0]);
    }

    public void Program1()
    {
        //용접툴 위치로 이동
        this.MoveJ(waypoints[1]);
        //용접툴 부착
        this.Connect(true);
        //대기시간
        this.Wait(100);

        this.MoveL(waypoints[3]);
        this.MoveL(waypoints[4]);
        this.MoveL(waypoints[5]);
        this.MoveL(waypoints[6]);

        //용접툴 켜기
        this.Action(true);
        this.Wait(1000);

        this.MoveC(waypoints[7], waypoints[8]);
        this.MoveC(waypoints[9], waypoints[6]);

        this.MoveC(waypoints[7], waypoints[8], 200, 60, Pattern.Continue);
        this.MoveC(waypoints[9], waypoints[6]);

        //용접툴 끄기
        this.Action(false);
        this.Wait(100);

        //용접툴 놓기
        this.MoveJ(waypoints[2]);
        this.Connect(false);
        //원점 복귀
        this.MoveJ(waypoints[0]);
    }

    public void Program2()
    {
        this.MoveJ(waypoints[10]);
        this.Connect(true);
        this.Wait(500);


        this.MoveL(waypoints[12]);
        this.Action(true, 300);
        this.MoveL(waypoints[13]);
        this.MoveL(waypoints[14]);
        this.MoveL(waypoints[15]);
        this.MoveL(waypoints[16]);
        this.Action(false, 300);

        this.MoveL(waypoints[15]);
        this.Action(false, 1000);

        this.MoveL(waypoints[16]);
        this.Action(true, 300);

        this.MoveL(waypoints[15]);
        this.MoveL(waypoints[14]);
        this.MoveL(waypoints[13]);
        this.MoveL(waypoints[12]);
        this.Action(false);

        this.MoveJ(waypoints[0]);
    }
}
