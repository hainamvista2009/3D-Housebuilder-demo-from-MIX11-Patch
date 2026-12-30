//Maya ASCII 2011 scene
requires maya "2011";
currentUnit -l centimeter -a degree -t film;
createNode script -n "upAxisScriptNode";
	setAttr ".b" -type "string" "string $currentAxis = `upAxis -q -ax`; if ($currentAxis != \"y\") { upAxis -ax \"y\"; viewSet -home persp; }";
	setAttr ".st" 2;
createNode transform -n "LargeWindow";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "LargeWindow";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "pCube3" -p "|LargeWindow";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCube3";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "pCube5" -p "|LargeWindow";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCube5";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "pCube7" -p "|LargeWindow";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCube7";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "null0";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "null0";
	setAttr ".t" -type "double3" -1.275510 0.996071 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "null1";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "null1";
	setAttr ".t" -type "double3" 1.273472 1.004628 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode lambert -n "lambert1_1";
	setAttr ".dc" 1.000000;
	setAttr ".c" -type "float3" 0.400000 0.400000 0.400000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert1-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert1";
createNode shadingEngine -n "lambert1_1SG";
createNode materialInfo -n "materialInfo_1";
createNode lambert -n "lambert1_1_1";
	setAttr ".dc" 1.000000;
	setAttr ".c" -type "float3" 0.400000 0.400000 0.400000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert1-fx_1";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert1_1";
createNode shadingEngine -n "lambert1_1_1SG";
createNode materialInfo -n "materialInfo_2";
createNode lambert -n "lambert2";
	setAttr ".dc" 1.000000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert2-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert2";
createNode shadingEngine -n "lambert2SG";
createNode materialInfo -n "materialInfo_3";
createNode place2dTexture -n "place2dTexture_1";
createNode lambert -n "lambert3";
	setAttr ".dc" 1.000000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert3-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert3";
createNode shadingEngine -n "lambert3SG";
createNode materialInfo -n "materialInfo_4";
createNode place2dTexture -n "place2dTexture_2";
createNode lambert -n "lambert4";
	setAttr ".dc" 1.000000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert4-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert4";
createNode shadingEngine -n "lambert4SG";
createNode materialInfo -n "materialInfo_5";
createNode place2dTexture -n "place2dTexture_3";
createNode file -n "LWindow_initialShadingGroup_pCube3_fnbake1";
	setAttr ".ftn" -type "string" "./LWindow-initialShadingGroup-pCube3.jpg";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "LWindow_initialShadingGroup_pCube3_fnbake1";
createNode file -n "LWindow_initialShadingGroup_pCube5_fnbake1";
	setAttr ".ftn" -type "string" "./LWindow-initialShadingGroup-pCube5.jpg";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "LWindow_initialShadingGroup_pCube5_fnbake1";
createNode file -n "LWindow_initialShadingGroup_pCube7_fnbake1";
	setAttr ".ftn" -type "string" "./LWindow-initialShadingGroup-pCube7.jpg";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "LWindow_initialShadingGroup_pCube7_fnbake1";
createNode mesh -n "pCubeShape3" -p "|LargeWindow|pCube3";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCubeShape3";
	setAttr ".vt[0:19]" -1.070250 -0.792778 -0.005161 -1.070250 -0.792778 0.054004 -1.070250 0.792778 -0.005161 -1.070250 0.792778 0.054004 1.070250 0.792778 -0.005161 1.070250 0.792778 0.054004 1.070250 -0.792778 -0.005161 1.070250 -0.792778 0.054004 -1.111517 -0.834045 -0.005161 -1.111517 -0.834045 0.054004 -1.111517 0.834045 0.054004 -1.111517 0.834045 -0.005161 1.111517 0.834045 0.054004 1.111517 0.834045 -0.005161 1.111517 -0.834045 0.054004 1.111517 -0.834045 -0.005161 1.070250 -0.792778 0.013349 -1.070250 -0.792778 0.013349 1.070250 0.792778 0.013349 -1.070250 0.792778 0.013349;
	setAttr ".n[0:107]" -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000;
	setAttr ".usz" 1.000000;
	setAttr ".uvst[0].uvsn" -type "string" "pCubeShape3-pCubeShape3-pCubeShape3-map1";
	setAttr ".cuvs" -type "string" "pCubeShape3-pCubeShape3-pCubeShape3-map1";
	setAttr ".uvst[0].uvsp[0:51]" 0.247678 0.001992 0.487699 0.001992 0.487699 0.254508 0.247678 0.254508 0.171111 0.258155 0.411133 0.258155 0.411133 0.507433 0.171111 0.507433 0.001820 0.001993 0.241841 0.001993 0.241841 0.254510 0.001820 0.254510 0.416737 0.258154 0.656759 0.258154 0.656759 0.507432 0.416737 0.507432 0.172906 0.511079 0.412928 0.511079 0.412928 0.751101 0.172906 0.751101 0.497985 0.008239 0.738008 0.008239 0.738008 0.248261 0.497985 0.248261 0.493358 0.001992 0.742635 0.001992 0.742635 0.254508 0.493358 0.254508 0.666991 0.264401 0.666991 0.504424 0.662363 0.510671 0.662363 0.258155 0.907013 0.504424 0.911640 0.510671 0.907013 0.264401 0.911640 0.258155 0.911641 0.757986 0.911641 0.998008 0.746708 0.998008 0.746708 0.757986 0.583519 0.511078 0.583519 0.751100 0.418586 0.751100 0.418586 0.511078 0.754426 0.514317 0.754426 0.754340 0.589494 0.754340 0.589494 0.514317 0.166753 0.258156 0.166753 0.498180 0.001820 0.498180 0.001820 0.258156;
	setAttr ".ed[0:53]" 8 9 0 9 11 0 8 11 0 9 10 0 10 11 0 10 13 0 11 13 0 10 12 0 12 13 0 12 15 0 13 15 0 12 14 0 14 15 0 8 14 0 8 15 0 9 14 0 16 17 0 16 19 0 17 19 0 16 18 0 18 19 0 0 6 0 0 4 0 4 6 0 0 2 0 2 4 0 1 3 0 3 9 0 1 9 0 3 10 0 0 11 0 2 11 0 0 8 0 3 5 0 5 10 0 5 12 0 2 13 0 4 13 0 5 7 0 7 12 0 7 14 0 4 15 0 6 15 0 1 7 0 1 14 0 6 8 0 7 17 0 1 17 0 7 16 0 5 16 0 5 18 0 3 18 0 3 19 0 1 19 0;
	setAttr ".fc[0:35]" -type "polyFaces"  
		f 3 0 1 -3
		mu 0 3 0 1 3 
		f 3 -2 3 4
		mu 0 3 3 1 2 
		f 3 -5 5 -7
		mu 0 3 4 5 7 
		f 3 -6 7 8
		mu 0 3 7 5 6 
		f 3 -9 9 -11
		mu 0 3 8 9 11 
		f 3 -10 11 12
		mu 0 3 11 9 10 
		f 3 -13 -14 14
		mu 0 3 12 13 15 
		f 3 13 -16 -1
		mu 0 3 15 13 14 
		f 3 -17 17 -19
		mu 0 3 16 17 19 
		f 3 -18 19 20
		mu 0 3 19 17 18 
		f 3 -22 22 23
		mu 0 3 20 21 23 
		f 3 -23 24 25
		mu 0 3 23 21 22 
		f 3 26 27 -29
		mu 0 3 28 29 31 
		f 3 -28 29 -4
		mu 0 3 31 29 30 
		f 3 -25 30 -32
		mu 0 3 22 21 26 
		f 3 -31 32 2
		mu 0 3 26 21 25 
		f 3 33 34 -30
		mu 0 3 29 32 30 
		f 3 -35 35 -8
		mu 0 3 30 32 33 
		f 3 -26 36 -38
		mu 0 3 23 22 27 
		f 3 -37 31 6
		mu 0 3 27 22 26 
		f 3 38 39 -36
		mu 0 3 32 34 33 
		f 3 -40 40 -12
		mu 0 3 33 34 35 
		f 3 -24 41 -43
		mu 0 3 20 23 24 
		f 3 -42 37 10
		mu 0 3 24 23 27 
		f 3 -44 44 -41
		mu 0 3 34 28 35 
		f 3 -45 28 15
		mu 0 3 35 28 31 
		f 3 21 45 -33
		mu 0 3 21 20 25 
		f 3 -46 42 -15
		mu 0 3 25 20 24 
		f 3 43 46 -48
		mu 0 3 36 37 39 
		f 3 -47 48 16
		mu 0 3 39 37 38 
		f 3 -39 49 -49
		mu 0 3 40 41 43 
		f 3 -50 50 -20
		mu 0 3 43 41 42 
		f 3 -34 51 -51
		mu 0 3 44 45 47 
		f 3 -52 52 -21
		mu 0 3 47 45 46 
		f 3 -27 53 -53
		mu 0 3 48 49 51 
		f 3 -54 47 18
		mu 0 3 51 49 50;
createNode mesh -n "pCubeShape5" -p "|LargeWindow|pCube5";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCubeShape5";
	setAttr ".vt[0:7]" -0.149339 -0.824012 -0.021362 -0.149339 -0.824012 0.036088 -0.149339 0.818773 -0.021362 -0.149339 0.818773 0.036088 -0.091889 0.818773 -0.021362 -0.091889 0.818773 0.036088 -0.091889 -0.824012 -0.021362 -0.091889 -0.824012 0.036088;
	setAttr ".n[0:35]" -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000;
	setAttr ".usz" 1.000000;
	setAttr ".uvst[0].uvsn" -type "string" "pCubeShape5-pCubeShape5-pCubeShape5-map1";
	setAttr ".cuvs" -type "string" "pCubeShape5-pCubeShape5-pCubeShape5-map1";
	setAttr ".uvst[0].uvsp[0:23]" 0.338705 0.001992 0.668184 0.001992 0.668184 0.331471 0.338705 0.331471 0.338705 0.998008 0.338705 0.668529 0.668184 0.668529 0.668184 0.998008 0.001890 0.001992 0.331369 0.001992 0.331369 0.331473 0.001890 0.331473 0.617659 0.335259 0.947138 0.335259 0.947138 0.664738 0.617659 0.664738 0.282358 0.335262 0.611837 0.335262 0.611837 0.664741 0.282358 0.664741 0.001890 0.668529 0.331369 0.668529 0.331369 0.998008 0.001890 0.998008;
	setAttr ".ed[0:17]" 0 1 0 1 2 0 0 2 0 1 3 0 2 3 0 3 4 0 2 4 0 3 5 0 4 5 0 5 6 0 4 6 0 5 7 0 6 7 0 0 7 0 0 6 0 1 7 0 3 7 0 0 4 0;
	setAttr ".fc[0:11]" -type "polyFaces"  
		f 3 0 1 -3
		mu 0 3 0 1 3 
		f 3 -2 3 -5
		mu 0 3 3 1 2 
		f 3 4 5 -7
		mu 0 3 4 5 7 
		f 3 -6 7 -9
		mu 0 3 7 5 6 
		f 3 8 9 -11
		mu 0 3 8 9 11 
		f 3 -10 11 -13
		mu 0 3 11 9 10 
		f 3 12 -14 14
		mu 0 3 12 13 15 
		f 3 13 -16 -1
		mu 0 3 15 13 14 
		f 3 15 -17 -4
		mu 0 3 16 17 19 
		f 3 16 -12 -8
		mu 0 3 19 17 18 
		f 3 -15 17 10
		mu 0 3 20 21 23 
		f 3 -18 2 6
		mu 0 3 23 21 22;
createNode mesh -n "pCubeShape7" -p "|LargeWindow|pCube7";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCubeShape7";
	setAttr ".vt[0:19]" -1.133993 -0.839995 -0.011334 -1.133993 -0.839995 0.051354 -1.133993 0.839995 -0.011334 -1.133993 0.839995 0.051354 1.133994 0.839995 -0.011334 1.133994 0.839995 0.051354 1.133994 -0.839995 -0.011334 1.133994 -0.839995 0.051354 -1.177718 -0.883720 -0.011334 -1.177718 -0.883720 0.051354 -1.177718 0.883719 0.051354 -1.177718 0.883719 -0.011334 1.177718 0.883719 0.051354 1.177718 0.883719 -0.011334 1.177718 -0.883720 0.051354 1.177718 -0.883720 -0.011334 1.133994 -0.839995 0.008277 -1.133993 -0.839995 0.008277 1.133994 0.839995 0.008277 -1.133993 0.839995 0.008277;
	setAttr ".n[0:107]" -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000;
	setAttr ".usz" 1.000000;
	setAttr ".uvst[0].uvsn" -type "string" "pCubeShape7-pCubeShape7-pCubeShape7-map1";
	setAttr ".cuvs" -type "string" "pCubeShape7-pCubeShape7-pCubeShape7-map1";
	setAttr ".uvst[0].uvsp[0:51]" 0.247678 0.001992 0.487699 0.001992 0.487699 0.254508 0.247678 0.254508 0.171111 0.258155 0.411133 0.258155 0.411133 0.507433 0.171111 0.507433 0.001820 0.001993 0.241841 0.001993 0.241841 0.254510 0.001820 0.254510 0.416737 0.258154 0.656759 0.258154 0.656759 0.507432 0.416737 0.507432 0.172906 0.511079 0.412928 0.511079 0.412928 0.751101 0.172906 0.751101 0.497985 0.008239 0.738008 0.008239 0.738008 0.248261 0.497985 0.248261 0.493358 0.001992 0.742635 0.001992 0.742635 0.254508 0.493358 0.254508 0.666991 0.264401 0.666991 0.504424 0.662363 0.510671 0.662363 0.258155 0.907013 0.504424 0.911640 0.510671 0.907013 0.264401 0.911640 0.258155 0.911641 0.757986 0.911641 0.998008 0.746708 0.998008 0.746708 0.757986 0.583519 0.511078 0.583519 0.751100 0.418586 0.751100 0.418586 0.511078 0.754426 0.514317 0.754426 0.754340 0.589494 0.754340 0.589494 0.514317 0.166753 0.258156 0.166753 0.498180 0.001820 0.498180 0.001820 0.258156;
	setAttr ".ed[0:53]" 8 9 0 9 11 0 8 11 0 9 10 0 10 11 0 10 13 0 11 13 0 10 12 0 12 13 0 12 15 0 13 15 0 12 14 0 14 15 0 8 14 0 8 15 0 9 14 0 16 17 0 16 19 0 17 19 0 16 18 0 18 19 0 0 6 0 0 4 0 4 6 0 0 2 0 2 4 0 1 3 0 3 9 0 1 9 0 3 10 0 0 11 0 2 11 0 0 8 0 3 5 0 5 10 0 5 12 0 2 13 0 4 13 0 5 7 0 7 12 0 7 14 0 4 15 0 6 15 0 1 7 0 1 14 0 6 8 0 7 17 0 1 17 0 7 16 0 5 16 0 5 18 0 3 18 0 3 19 0 1 19 0;
	setAttr ".fc[0:35]" -type "polyFaces"  
		f 3 0 1 -3
		mu 0 3 0 1 3 
		f 3 -2 3 4
		mu 0 3 3 1 2 
		f 3 -5 5 -7
		mu 0 3 4 5 7 
		f 3 -6 7 8
		mu 0 3 7 5 6 
		f 3 -9 9 -11
		mu 0 3 8 9 11 
		f 3 -10 11 12
		mu 0 3 11 9 10 
		f 3 -13 -14 14
		mu 0 3 12 13 15 
		f 3 13 -16 -1
		mu 0 3 15 13 14 
		f 3 -17 17 -19
		mu 0 3 16 17 19 
		f 3 -18 19 20
		mu 0 3 19 17 18 
		f 3 -22 22 23
		mu 0 3 20 21 23 
		f 3 -23 24 25
		mu 0 3 23 21 22 
		f 3 26 27 -29
		mu 0 3 28 29 31 
		f 3 -28 29 -4
		mu 0 3 31 29 30 
		f 3 -25 30 -32
		mu 0 3 22 21 26 
		f 3 -31 32 2
		mu 0 3 26 21 25 
		f 3 33 34 -30
		mu 0 3 29 32 30 
		f 3 -35 35 -8
		mu 0 3 30 32 33 
		f 3 -26 36 -38
		mu 0 3 23 22 27 
		f 3 -37 31 6
		mu 0 3 27 22 26 
		f 3 38 39 -36
		mu 0 3 32 34 33 
		f 3 -40 40 -12
		mu 0 3 33 34 35 
		f 3 -24 41 -43
		mu 0 3 20 23 24 
		f 3 -42 37 10
		mu 0 3 24 23 27 
		f 3 -44 44 -41
		mu 0 3 34 28 35 
		f 3 -45 28 15
		mu 0 3 35 28 31 
		f 3 21 45 -33
		mu 0 3 21 20 25 
		f 3 -46 42 -15
		mu 0 3 25 20 24 
		f 3 43 46 -48
		mu 0 3 36 37 39 
		f 3 -47 48 16
		mu 0 3 39 37 38 
		f 3 -39 49 -49
		mu 0 3 40 41 43 
		f 3 -50 50 -20
		mu 0 3 43 41 42 
		f 3 -34 51 -51
		mu 0 3 44 45 47 
		f 3 -52 52 -21
		mu 0 3 47 45 46 
		f 3 -27 53 -53
		mu 0 3 48 49 51 
		f 3 -54 47 18
		mu 0 3 51 49 50;
connectAttr "lambert1_1SG.msg" "materialInfo_1.sg";
connectAttr "lambert1_1SG.pa" ":renderPartition.st" -na;
connectAttr "lambert1_1.oc" "lambert1_1SG.ss";
connectAttr "lambert1_1.msg" "materialInfo_1.m";
connectAttr "lambert1_1_1SG.msg" "materialInfo_2.sg";
connectAttr "lambert1_1_1SG.pa" ":renderPartition.st" -na;
connectAttr "lambert1_1_1.oc" "lambert1_1_1SG.ss";
connectAttr "lambert1_1_1.msg" "materialInfo_2.m";
connectAttr "lambert2SG.msg" "materialInfo_3.sg";
connectAttr "lambert2SG.pa" ":renderPartition.st" -na;
connectAttr "lambert2.oc" "lambert2SG.ss";
connectAttr "lambert2.msg" "materialInfo_3.m";
connectAttr "lambert3SG.msg" "materialInfo_4.sg";
connectAttr "lambert3SG.pa" ":renderPartition.st" -na;
connectAttr "lambert3.oc" "lambert3SG.ss";
connectAttr "lambert3.msg" "materialInfo_4.m";
connectAttr "lambert4SG.msg" "materialInfo_5.sg";
connectAttr "lambert4SG.pa" ":renderPartition.st" -na;
connectAttr "lambert4.oc" "lambert4SG.ss";
connectAttr "lambert4.msg" "materialInfo_5.m";
connectAttr "|LargeWindow|pCube3|pCubeShape3.iog" "lambert2SG.dsm" -na;
connectAttr "|LargeWindow|pCube5|pCubeShape5.iog" "lambert3SG.dsm" -na;
connectAttr "|LargeWindow|pCube7|pCubeShape7.iog" "lambert4SG.dsm" -na;
connectAttr "lambert1_1.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert1_1_1.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert2.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert3.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert4.msg" ":defaultShaderList1.s" -na;
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[0].llnk";
connectAttr "lambert1_1SG.msg" "lightLinker1.lnk[0].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[0].sllk";
connectAttr "lambert1_1SG.msg" "lightLinker1.slnk[0].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[1].llnk";
connectAttr "lambert1_1_1SG.msg" "lightLinker1.lnk[1].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[1].sllk";
connectAttr "lambert1_1_1SG.msg" "lightLinker1.slnk[1].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[2].llnk";
connectAttr "lambert2SG.msg" "lightLinker1.lnk[2].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[2].sllk";
connectAttr "lambert2SG.msg" "lightLinker1.slnk[2].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[3].llnk";
connectAttr "lambert3SG.msg" "lightLinker1.lnk[3].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[3].sllk";
connectAttr "lambert3SG.msg" "lightLinker1.slnk[3].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[4].llnk";
connectAttr "lambert4SG.msg" "lightLinker1.lnk[4].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[4].sllk";
connectAttr "lambert4SG.msg" "lightLinker1.slnk[4].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[5].llnk";
connectAttr ":initialShadingGroup.msg" "lightLinker1.lnk[5].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[5].sllk";
connectAttr ":initialShadingGroup.msg" "lightLinker1.slnk[5].solk";
connectAttr "lightLinker1.msg" ":lightList1.ln[0]";
connectAttr "place2dTexture_1.o" "LWindow_initialShadingGroup_pCube3_fnbake1.uv";
connectAttr "place2dTexture_1.ofs" "LWindow_initialShadingGroup_pCube3_fnbake1.fs";
connectAttr "place2dTexture_1.vt1" "LWindow_initialShadingGroup_pCube3_fnbake1.vt1";
connectAttr "place2dTexture_1.vt2" "LWindow_initialShadingGroup_pCube3_fnbake1.vt2";
connectAttr "place2dTexture_1.vt3" "LWindow_initialShadingGroup_pCube3_fnbake1.vt3";
connectAttr "place2dTexture_1.vc1" "LWindow_initialShadingGroup_pCube3_fnbake1.vc1";
connectAttr "place2dTexture_1.of" "LWindow_initialShadingGroup_pCube3_fnbake1.of";
connectAttr "place2dTexture_1.s" "LWindow_initialShadingGroup_pCube3_fnbake1.s";
connectAttr "place2dTexture_1.c" "LWindow_initialShadingGroup_pCube3_fnbake1.c";
connectAttr "place2dTexture_1.tf" "LWindow_initialShadingGroup_pCube3_fnbake1.tf";
connectAttr "place2dTexture_1.mu" "LWindow_initialShadingGroup_pCube3_fnbake1.mu";
connectAttr "place2dTexture_1.mv" "LWindow_initialShadingGroup_pCube3_fnbake1.mv";
connectAttr "place2dTexture_1.wu" "LWindow_initialShadingGroup_pCube3_fnbake1.wu";
connectAttr "place2dTexture_1.wv" "LWindow_initialShadingGroup_pCube3_fnbake1.wv";
connectAttr "place2dTexture_1.n" "LWindow_initialShadingGroup_pCube3_fnbake1.n";
connectAttr "place2dTexture_1.r" "LWindow_initialShadingGroup_pCube3_fnbake1.ro";
connectAttr "place2dTexture_1.re" "LWindow_initialShadingGroup_pCube3_fnbake1.re";
connectAttr "place2dTexture_2.o" "LWindow_initialShadingGroup_pCube5_fnbake1.uv";
connectAttr "place2dTexture_2.ofs" "LWindow_initialShadingGroup_pCube5_fnbake1.fs";
connectAttr "place2dTexture_2.vt1" "LWindow_initialShadingGroup_pCube5_fnbake1.vt1";
connectAttr "place2dTexture_2.vt2" "LWindow_initialShadingGroup_pCube5_fnbake1.vt2";
connectAttr "place2dTexture_2.vt3" "LWindow_initialShadingGroup_pCube5_fnbake1.vt3";
connectAttr "place2dTexture_2.vc1" "LWindow_initialShadingGroup_pCube5_fnbake1.vc1";
connectAttr "place2dTexture_2.of" "LWindow_initialShadingGroup_pCube5_fnbake1.of";
connectAttr "place2dTexture_2.s" "LWindow_initialShadingGroup_pCube5_fnbake1.s";
connectAttr "place2dTexture_2.c" "LWindow_initialShadingGroup_pCube5_fnbake1.c";
connectAttr "place2dTexture_2.tf" "LWindow_initialShadingGroup_pCube5_fnbake1.tf";
connectAttr "place2dTexture_2.mu" "LWindow_initialShadingGroup_pCube5_fnbake1.mu";
connectAttr "place2dTexture_2.mv" "LWindow_initialShadingGroup_pCube5_fnbake1.mv";
connectAttr "place2dTexture_2.wu" "LWindow_initialShadingGroup_pCube5_fnbake1.wu";
connectAttr "place2dTexture_2.wv" "LWindow_initialShadingGroup_pCube5_fnbake1.wv";
connectAttr "place2dTexture_2.n" "LWindow_initialShadingGroup_pCube5_fnbake1.n";
connectAttr "place2dTexture_2.r" "LWindow_initialShadingGroup_pCube5_fnbake1.ro";
connectAttr "place2dTexture_2.re" "LWindow_initialShadingGroup_pCube5_fnbake1.re";
connectAttr "place2dTexture_3.o" "LWindow_initialShadingGroup_pCube7_fnbake1.uv";
connectAttr "place2dTexture_3.ofs" "LWindow_initialShadingGroup_pCube7_fnbake1.fs";
connectAttr "place2dTexture_3.vt1" "LWindow_initialShadingGroup_pCube7_fnbake1.vt1";
connectAttr "place2dTexture_3.vt2" "LWindow_initialShadingGroup_pCube7_fnbake1.vt2";
connectAttr "place2dTexture_3.vt3" "LWindow_initialShadingGroup_pCube7_fnbake1.vt3";
connectAttr "place2dTexture_3.vc1" "LWindow_initialShadingGroup_pCube7_fnbake1.vc1";
connectAttr "place2dTexture_3.of" "LWindow_initialShadingGroup_pCube7_fnbake1.of";
connectAttr "place2dTexture_3.s" "LWindow_initialShadingGroup_pCube7_fnbake1.s";
connectAttr "place2dTexture_3.c" "LWindow_initialShadingGroup_pCube7_fnbake1.c";
connectAttr "place2dTexture_3.tf" "LWindow_initialShadingGroup_pCube7_fnbake1.tf";
connectAttr "place2dTexture_3.mu" "LWindow_initialShadingGroup_pCube7_fnbake1.mu";
connectAttr "place2dTexture_3.mv" "LWindow_initialShadingGroup_pCube7_fnbake1.mv";
connectAttr "place2dTexture_3.wu" "LWindow_initialShadingGroup_pCube7_fnbake1.wu";
connectAttr "place2dTexture_3.wv" "LWindow_initialShadingGroup_pCube7_fnbake1.wv";
connectAttr "place2dTexture_3.n" "LWindow_initialShadingGroup_pCube7_fnbake1.n";
connectAttr "place2dTexture_3.r" "LWindow_initialShadingGroup_pCube7_fnbake1.ro";
connectAttr "place2dTexture_3.re" "LWindow_initialShadingGroup_pCube7_fnbake1.re";
connectAttr "LWindow_initialShadingGroup_pCube3_fnbake1.msg" ":defaultTextureList1.tx" -na;
connectAttr "LWindow_initialShadingGroup_pCube3_fnbake1.oc" "lambert2.c";
connectAttr "LWindow_initialShadingGroup_pCube3_fnbake1.msg" "materialInfo_3.t" -na;
connectAttr "LWindow_initialShadingGroup_pCube5_fnbake1.msg" ":defaultTextureList1.tx" -na;
connectAttr "LWindow_initialShadingGroup_pCube5_fnbake1.oc" "lambert3.c";
connectAttr "LWindow_initialShadingGroup_pCube5_fnbake1.msg" "materialInfo_4.t" -na;
connectAttr "LWindow_initialShadingGroup_pCube7_fnbake1.msg" ":defaultTextureList1.tx" -na;
connectAttr "LWindow_initialShadingGroup_pCube7_fnbake1.oc" "lambert4.c";
connectAttr "LWindow_initialShadingGroup_pCube7_fnbake1.msg" "materialInfo_5.t" -na;
