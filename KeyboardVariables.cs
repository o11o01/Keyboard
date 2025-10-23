using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Keyboard
{
    public  class KeyboardVariables
    {
        public  double columnSpacing { get; set; } = 21;
        public   double rowSpacing { get; set; } = 20;
        public  List<ColumnData> Columns { get; set; } = new()
    {
        new ColumnData { YOffset = 0, ZOffset = 0, Rotation = 15 },
        new ColumnData { YOffset = 0, ZOffset = 0, Rotation = 15 },
        new ColumnData { YOffset = 8.8, ZOffset = 1.5, Rotation = 15 },
        new ColumnData { YOffset = 5.2, ZOffset = 0.9, Rotation = 15 },
        new ColumnData { YOffset = -9.7, ZOffset = 1.1, Rotation = 25 }
    };



        public string BuildScad()
        {
            return $@"colCount = 4; 
columnSpacing = {columnSpacing};
rowSpacing={rowSpacing};
boardWidth = 17;
boardHeight = 20;
baseWidth = 14;
baseHeight = 14.25;
topWidth = 13.1;
topHeight = 13.5;
switchHeight = 1.7;
switchVariables = [
[{Columns[0].YOffset}, {Columns[0].ZOffset}, {Columns[0].Rotation}],
[{Columns[1].YOffset}, {Columns[1].ZOffset}, {Columns[1].Rotation}],
[{Columns[2].YOffset}, {Columns[2].ZOffset}, {Columns[2].Rotation}],
[{Columns[3].YOffset}, {Columns[3].ZOffset}, {Columns[3].Rotation}],
[{Columns[4].YOffset}, {Columns[4].ZOffset}, {Columns[4].Rotation}]
];
module switch()
{{
    
        
  
    
    polyhedron
        (
          points=
            [
              [baseWidth/2,baseHeight/2,-0.1],
              [baseWidth/2,-(baseHeight/2),-0.1],
              [-(baseWidth/2),-(baseHeight/2),-0.1],
              [-(baseWidth/2),baseHeight/2,-0.1],
              // the four points at base
              
              [topWidth/2,topHeight/2,switchHeight + 0.5],
              [topWidth/2,-(topHeight/2),switchHeight+ 0.5],
              [-(topWidth/2),-(topHeight/2),switchHeight+ 0.5],
              [-(topWidth/2),topHeight/2,switchHeight+ 0.5],
              //the four points at top
            ],
          faces=
            [
                [0,1,2,3],  // bottom
                [4,5,1,0],  // front
                [5,6,2,1],  // right
                [6,7,3,2],  // back
                [7,4,0,3],  // left
                [4,7,6,5]   // top 
            ]
        );


        translate([0, 0, -1.5])
        cube([16, 16, 4], center = true);
        
    
    
}}
module column(number)
        {{
            translate([number * columnSpacing, switchVariables[number][0], switchVariables[number][1]])
    switch ();
            height = tan(switchVariables[number][2]) * (0.5 * boardHeight);

            translate([number * columnSpacing, switchVariables[number][0], switchVariables[number][1]])
    translate([0, boardHeight, height])
    rotate([switchVariables[number][2], 0, 0])
    switch ();

            translate([number * columnSpacing, switchVariables[number][0], switchVariables[number][1]])
    translate([0, -boardHeight, height])
    rotate(- [switchVariables[number][2], 0, 0])
    switch ();

        }}


        module columnNew(number)
        {{


            columnPointsTop =
            [
                [-0.5*boardWidth,0.5*boardHeight,0],
        [-0.5*boardWidth,cos(switchVariables[number][2])*boardHeight*1.5,sin(switchVariables[number][2])*boardHeight],
        [0.5*boardWidth,cos(switchVariables[number][2])*boardHeight*1.5,sin(switchVariables[number][2])*boardHeight],
        [0.5*boardWidth,0.5*boardHeight,0],
        [0.5*boardWidth,-0.5*boardHeight,0],
        [0.5*boardWidth,-cos(switchVariables[number][2])*boardHeight*1.5,sin(switchVariables[number][2])*boardHeight],
        [-0.5*boardWidth,-cos(switchVariables[number][2])*boardHeight*1.5,sin(switchVariables[number][2])*boardHeight],
        [-0.5*boardWidth,-0.5*boardHeight,0]
            ];
            thickness = 4.7;
            bottomOffset = tan((switchVariables[number][2] * 0.5)) * thickness;
            columnPointsBottom =
            [
                [-0.5*boardWidth,0.5*boardHeight+bottomOffset,-thickness],
        [-0.5*boardWidth,columnPointsTop[1][1] + 2*bottomOffset,columnPointsTop[1][2] - thickness],
        [0.5*boardWidth,columnPointsTop[2][1] + 2*bottomOffset,columnPointsTop[2][2] - thickness],
        [0.5*boardWidth,columnPointsTop[3][1] + bottomOffset,columnPointsTop[3][2] - thickness],
        [0.5*boardWidth,columnPointsTop[4][1] - bottomOffset,columnPointsTop[4][2] - thickness],
        [0.5*boardWidth,columnPointsTop[5][1] - 2*bottomOffset,columnPointsTop[5][2] - thickness],
        [-0.5*boardWidth,columnPointsTop[6][1] - 2*bottomOffset,columnPointsTop[6][2] - thickness],
        [-0.5*boardWidth,columnPointsTop[7][1] - bottomOffset,columnPointsTop[7][2] - thickness]
            ];
            translate([number * columnSpacing, switchVariables[number][0], switchVariables[number][1] + 1.7])
            polyhedron
        (
          points =
            [
              columnPointsTop[0],
              columnPointsTop[1],
              columnPointsTop[2],
              columnPointsTop[3],
              columnPointsTop[4],
              columnPointsTop[5],
              columnPointsTop[6],
              columnPointsTop[7],
              columnPointsBottom[0],
              columnPointsBottom[1],
              columnPointsBottom[2],
              columnPointsBottom[3],
              columnPointsBottom[4],
              columnPointsBottom[5],
              columnPointsBottom[6],
              columnPointsBottom[7],
            ],
          faces =
            [
                [3,4,7,0],
                [1,2,3,0],
                [5,6,7,4],

                [15,12,11,8],
                [11,10,9,8],
                [15,14,13,12],

                [7,15,8,0],
                [8,9,1,0],

                [9,10,2,1],

                [10,11,3,2],
                [11,12,4,3],
                [4,12,13,5],

                [13,14,6,5],

                [6,14,15,7]
            ]
        );
        }}
        module Loft(number)
        {{

            thickness = 4.7;
            bottomOffset = tan((switchVariables[number][2] * 0.5)) * thickness;
            //translate([number * columnSpacing ,switchVariables[number][0],switchVariables[number][1] +1.7])
            loftPointsOne =
            [
            [0.5*boardWidth,cos(switchVariables[number][2])*boardHeight*1.5,sin(switchVariables[number][2])*boardHeight],
    [0.5*boardWidth,0.5*boardHeight,0],
    [0.5*boardWidth,-0.5*boardHeight,0],
    [0.5*boardWidth,-cos(switchVariables[number][2])*boardHeight*1.5,sin(switchVariables[number][2])*boardHeight],

    [0.5*boardWidth,cos(switchVariables[number][2])*boardHeight*1.5 +2*bottomOffset,sin(switchVariables[number][2])*boardHeight -thickness],
    [0.5*boardWidth,0.5*boardHeight+bottomOffset,-thickness],
    [0.5*boardWidth,-0.5*boardHeight-bottomOffset,-thickness],
    [0.5*boardWidth,-cos(switchVariables[number][2])*boardHeight*1.5-2*bottomOffset,sin(switchVariables[number][2])*boardHeight-thickness],
   ];
            translationVectorOne = [number * columnSpacing, switchVariables[number][0], switchVariables[number][1] + 1.7];

            {{
                loftPointsTwo =
                [
                [-0.5*boardWidth,cos(switchVariables[number + 1][2])*boardHeight*1.5,sin(switchVariables[number + 1][2])*boardHeight],
    [-0.5*boardWidth,0.5*boardHeight,0],
    [-0.5*boardWidth,-0.5*boardHeight,0],
    [-0.5*boardWidth,-cos(switchVariables[number + 1][2])*boardHeight*1.5,sin(switchVariables[number+ 1][2])*boardHeight],

    [-0.5*boardWidth,cos(switchVariables[number+ 1][2])*boardHeight*1.5 +2*bottomOffset,sin(switchVariables[number+ 1][2])*boardHeight -thickness],
    [-0.5*boardWidth,0.5*boardHeight+bottomOffset,-thickness],
    [-0.5*boardWidth,-0.5*boardHeight-bottomOffset,-thickness],
    [-0.5*boardWidth,-cos(switchVariables[number+ 1][2])*boardHeight*1.5-2*bottomOffset,sin(switchVariables[number+ 1][2])*boardHeight-thickness],

    ];
            }}
            translationVectorTwo = [(number + 1) * columnSpacing, switchVariables[number + 1][0], switchVariables[number + 1][1] + 1.7];
            polyhedron
                (
                  points =
                    [
                    loftPointsOne[0]+translationVectorOne,
            loftPointsOne[1]+translationVectorOne,
            loftPointsOne[2]+translationVectorOne,
            loftPointsOne[3]+translationVectorOne,

            loftPointsOne[4]+translationVectorOne,
            loftPointsOne[5]+translationVectorOne,
            loftPointsOne[6]+translationVectorOne,
            loftPointsOne[7]+translationVectorOne,


            loftPointsTwo[0] + translationVectorTwo,
            loftPointsTwo[1]+translationVectorTwo,
            loftPointsTwo[2]+translationVectorTwo,
            loftPointsTwo[3]+translationVectorTwo,
            loftPointsTwo[4]+translationVectorTwo,
            loftPointsTwo[5]+translationVectorTwo,
            loftPointsTwo[6]+translationVectorTwo,
            loftPointsTwo[7]+translationVectorTwo,
                    ],
                  faces =
                    [
                        [4,12,8,0],

                [8,9,1,0],
                [9,10,2,1],
                [10,11,3,2],

                [11,15,7,3],

                [7,15,14,6],
                [6,14,13,5],
                [5,13,12,4],

                [0,1,5,4],
                [1,2,6,5],
                [2,3,7,6],

                [12,13,9,8],
                [13,14,10,9],
                [14,15,11,10]
                    ]
                );


        }}
        module Board()
        {{
            union()
            {{
                columnNew(number = 0);
                columnNew(number = 1);
                columnNew(number = 2);
                columnNew(number = 3);
                columnNew(number = 4);

                Loft(number = 0);
                Loft(number = 1);
                Loft(number = 2);
                Loft(number = 3);
            }}
        }}

        difference()
        {{
            Board();
            column(0);
            column(1);
            column(2);
            column(3);
            column(4);
        }}
";
        }

    }
    public class ColumnData
    {
        public double YOffset { get; set; }
        public double ZOffset { get; set; }
        public double Rotation { get; set; }
    }
}
