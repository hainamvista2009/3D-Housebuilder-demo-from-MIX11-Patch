//Maya ASCII 2011 scene
requires maya "2011";
currentUnit -l centimeter -a degree -t film;
createNode script -n "upAxisScriptNode";
	setAttr ".b" -type "string" "string $currentAxis = `upAxis -q -ax`; if ($currentAxis != \"y\") { upAxis -ax \"y\"; viewSet -home persp; }";
	setAttr ".st" 2;
createNode transform -n "lamp";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "lamp";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "pCube85" -p "|lamp";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCube85";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "pCube86" -p "|lamp";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCube86";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "pPyramid1" -p "|lamp";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pPyramid1";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "pCube87" -p "|lamp";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCube87";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "pCube88" -p "|lamp";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCube88";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "pCube89" -p "|lamp";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCube89";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "null0";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "null0";
	setAttr ".t" -type "double3" -0.286945 0.358681 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "null1";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "null1";
	setAttr ".t" -type "double3" 0.282461 0.358681 0.000000;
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
createNode lambert -n "lambert2";
	setAttr ".dc" 1.000000;
	setAttr ".c" -type "float3" 0.500000 0.500000 0.500000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert2-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert2";
createNode shadingEngine -n "lambert2SG";
createNode materialInfo -n "materialInfo_2";
createNode place2dTexture -n "place2dTexture_1";
createNode lambert -n "lambert3";
	setAttr ".dc" 1.000000;
	setAttr ".c" -type "float3" 0.500000 0.500000 0.500000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert3-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert3";
createNode shadingEngine -n "lambert3SG";
createNode materialInfo -n "materialInfo_3";
createNode place2dTexture -n "place2dTexture_2";
createNode lambert -n "lambert4";
	setAttr ".dc" 1.000000;
	setAttr ".c" -type "float3" 0.500000 0.500000 0.500000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert4-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert4";
createNode shadingEngine -n "lambert4SG";
createNode materialInfo -n "materialInfo_4";
createNode place2dTexture -n "place2dTexture_3";
createNode lambert -n "lambert5";
	setAttr ".dc" 1.000000;
	setAttr ".c" -type "float3" 0.500000 0.500000 0.500000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert5-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert5";
createNode shadingEngine -n "lambert5SG";
createNode materialInfo -n "materialInfo_5";
createNode place2dTexture -n "place2dTexture_4";
createNode lambert -n "lambert6";
	setAttr ".dc" 1.000000;
	setAttr ".c" -type "float3" 0.500000 0.500000 0.500000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert6-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert6";
createNode shadingEngine -n "lambert6SG";
createNode materialInfo -n "materialInfo_6";
createNode place2dTexture -n "place2dTexture_5";
createNode lambert -n "lambert7";
	setAttr ".dc" 1.000000;
	setAttr ".c" -type "float3" 0.500000 0.500000 0.500000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert7-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert7";
createNode shadingEngine -n "lambert7SG";
createNode materialInfo -n "materialInfo_7";
createNode place2dTexture -n "place2dTexture_6";
createNode file -n "planter_initialShadingGroup_pCube85_fnbake1";
	setAttr ".ftn" -type "string" "./planter-initialShadingGroup-pCube85.jpg";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "planter_initialShadingGroup_pCube85_fnbake1";
createNode file -n "planter_initialShadingGroup_pCube86_fnbake1";
	setAttr ".ftn" -type "string" "./planter-initialShadingGroup-pCube86.jpg";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "planter_initialShadingGroup_pCube86_fnbake1";
createNode file -n "planter_initialShadingGroup_pPyramid1_fnbake1";
	setAttr ".ftn" -type "string" "./planter-initialShadingGroup-pPyramid1.jpg";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "planter_initialShadingGroup_pPyramid1_fnbake1";
createNode file -n "planter_initialShadingGroup_pCube87_fnbake1";
	setAttr ".ftn" -type "string" "./planter-initialShadingGroup-pCube87.jpg";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "planter_initialShadingGroup_pCube87_fnbake1";
createNode file -n "planter_initialShadingGroup_pCube88_fnbake1";
	setAttr ".ftn" -type "string" "./planter-initialShadingGroup-pCube88.jpg";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "planter_initialShadingGroup_pCube88_fnbake1";
createNode file -n "planter_initialShadingGroup_pCube89_fnbake1";
	setAttr ".ftn" -type "string" "./planter-initialShadingGroup-pCube89.jpg";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "planter_initialShadingGroup_pCube89_fnbake1";
createNode mesh -n "pCubeShape85" -p "|lamp|pCube85";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCubeShape15";
	setAttr ".vt[0:7]" -0.127174 -0.124968 -0.006013 -0.127174 -0.124968 0.032275 -0.127174 0.354673 -0.006013 -0.127174 0.354673 0.032275 0.127174 0.354673 -0.006013 0.127174 0.354673 0.032275 0.127174 -0.124968 -0.006013 0.127174 -0.124968 0.032275;
	setAttr ".n[0:35]" -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000;
	setAttr ".usz" 1.000000;
	setAttr ".uvst[0].uvsn" -type "string" "pCubeShape15-pCubeShape15-pCubeShape15-map1";
	setAttr ".cuvs" -type "string" "pCubeShape15-pCubeShape15-pCubeShape15-map1";
	setAttr ".uvst[0].uvsp[0:23]" 0.001890 0.001992 0.331371 0.001992 0.331371 0.331472 0.001890 0.331472 0.338705 0.001992 0.668185 0.001992 0.668185 0.331472 0.338705 0.331472 0.617659 0.335260 0.947139 0.335260 0.947139 0.664740 0.617659 0.664740 0.282356 0.335260 0.611836 0.335260 0.611836 0.664740 0.282356 0.664740 0.001890 0.668528 0.331371 0.668528 0.331371 0.998008 0.001890 0.998008 0.338705 0.668528 0.668185 0.668528 0.668185 0.998008 0.338705 0.998008;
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
createNode mesh -n "pCubeShape86" -p "|lamp|pCube86";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCubeShape86";
	setAttr ".vt[0:39]" -0.148539 -0.354673 0.178252 -0.148539 -0.354673 0.467965 -0.148539 0.263392 0.178252 -0.148539 0.263392 0.467965 0.148539 0.263392 0.178252 0.148539 0.263392 0.467965 0.148539 -0.354673 0.178252 0.148539 -0.354673 0.467965 -0.148539 -0.322768 0.217713 -0.148539 -0.322768 0.428504 -0.148539 0.231486 0.428504 -0.148539 0.231486 0.217713 0.148539 0.231486 0.217713 0.148539 0.231486 0.428504 0.148539 -0.322768 0.428504 0.148539 -0.322768 0.217713 0.108075 -0.322768 0.467965 -0.108075 -0.322768 0.467965 0.108075 0.231486 0.467965 -0.108075 0.231486 0.467965 0.108075 -0.322768 0.178252 -0.108075 -0.322768 0.178252 -0.108075 0.231486 0.178252 0.108075 0.231486 0.178252 -0.113667 -0.322768 0.217713 -0.113667 -0.322768 0.428504 -0.113667 0.231486 0.428504 -0.113667 0.231486 0.217713 0.113667 0.231486 0.217713 0.113667 0.231486 0.428504 0.113667 -0.322768 0.428504 0.113667 -0.322768 0.217713 0.108075 -0.322768 0.433093 -0.108075 -0.322768 0.433093 0.108075 0.231486 0.433093 -0.108075 0.231486 0.433093 0.108075 -0.322768 0.213124 -0.108075 -0.322768 0.213124 -0.108075 0.231486 0.213124 0.108075 0.231486 0.213124;
	setAttr ".n[0:165]" -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000;
	setAttr ".n[166:227]" 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000;
	setAttr ".usz" 1.000000;
	setAttr ".uvst[0].uvsn" -type "string" "pCubeShape86-pCubeShape86-pCubeShape86-map1";
	setAttr ".cuvs" -type "string" "pCubeShape86-pCubeShape86-pCubeShape86-map1";
	setAttr ".uvst[0].uvsp[0:119]" 0.777833 0.421527 0.923261 0.421527 0.923261 0.794437 0.777833 0.794437 0.001843 0.998008 0.001843 0.798129 0.201721 0.798129 0.201721 0.998008 0.626728 0.421527 0.772157 0.421527 0.772157 0.794437 0.626728 0.794437 0.207563 0.998008 0.207563 0.798129 0.407442 0.798129 0.407442 0.998008 0.475624 0.421527 0.621053 0.421527 0.621053 0.794437 0.475624 0.794437 0.324520 0.421527 0.469949 0.421527 0.469949 0.794437 0.324520 0.794437 0.001843 0.001992 0.201721 0.001992 0.174496 0.023458 0.029068 0.023458 0.201721 0.417835 0.174496 0.396368 0.001843 0.417835 0.029068 0.396368 0.207563 0.001992 0.407442 0.001992 0.380217 0.023459 0.234788 0.023459 0.407442 0.417835 0.380217 0.396368 0.207563 0.417835 0.234788 0.396368 0.414906 0.001992 0.614785 0.001992 0.587560 0.023458 0.442131 0.023458 0.614785 0.417835 0.587560 0.396368 0.414906 0.417835 0.442131 0.396368 0.622249 0.001992 0.822128 0.001992 0.794903 0.023458 0.649474 0.023458 0.822128 0.417835 0.794903 0.396368 0.622249 0.417835 0.649474 0.396368 0.445557 0.943558 0.445557 0.798129 0.469020 0.798129 0.469020 0.943558 0.318845 0.421527 0.318845 0.794437 0.295382 0.794437 0.295382 0.421527 0.499670 0.798129 0.499670 0.943558 0.476208 0.943558 0.476208 0.798129 0.266243 0.794437 0.266243 0.421527 0.289706 0.421527 0.289706 0.794437 0.506859 0.943558 0.506859 0.798129 0.530321 0.798129 0.530321 0.943558 0.237105 0.794437 0.237105 0.421527 0.260568 0.421527 0.260568 0.794437 0.438369 0.798129 0.438369 0.943558 0.414906 0.943558 0.414906 0.798129 0.231429 0.421527 0.231429 0.794437 0.207967 0.794437 0.207967 0.421527 0.622869 0.798130 0.622869 0.943558 0.598811 0.943558 0.598811 0.798130 0.202291 0.421527 0.202291 0.794437 0.178232 0.794437 0.178232 0.421527 0.561568 0.798130 0.561568 0.943558 0.537509 0.943558 0.537509 0.798130 0.172556 0.421527 0.172556 0.794437 0.148497 0.794437 0.148497 0.421527 0.629461 0.943558 0.629461 0.798130 0.653520 0.798130 0.653520 0.943558 0.118763 0.794437 0.118763 0.421527 0.142822 0.421527 0.142822 0.794437 0.568160 0.943558 0.568160 0.798130 0.592219 0.798130 0.592219 0.943558 0.089028 0.794437 0.089028 0.421527 0.113087 0.421527 0.113087 0.794437;
	setAttr ".ed[0:113]" 24 25 0 25 27 0 24 27 0 25 26 0 26 27 0 2 3 0 3 4 0 2 4 0 3 5 0 4 5 0 28 29 0 29 31 0 28 31 0 29 30 0 30 31 0 6 7 0 0 7 0 0 6 0 1 7 0 0 1 0 32 33 0 32 35 0 33 35 0 32 34 0 34 35 0 36 37 0 37 39 0 36 39 0 37 38 0 38 39 0 1 8 0 0 8 0 1 9 0 8 9 0 1 3 0 3 9 0 3 10 0 9 10 0 2 10 0 2 11 0 10 11 0 0 2 0 0 11 0 8 11 0 5 12 0 4 12 0 5 13 0 12 13 0 5 7 0 7 13 0 7 14 0 13 14 0 6 14 0 6 15 0 14 15 0 4 6 0 4 15 0 12 15 0 7 17 0 1 17 0 7 16 0 16 17 0 5 16 0 5 18 0 16 18 0 3 18 0 3 19 0 18 19 0 1 19 0 17 19 0 0 20 0 6 20 0 0 21 0 20 21 0 2 21 0 2 22 0 21 22 0 4 22 0 4 23 0 22 23 0 6 23 0 20 23 0 9 24 0 8 24 0 9 25 0 10 25 0 10 26 0 11 26 0 11 27 0 8 27 0 13 28 0 12 28 0 13 29 0 14 29 0 14 30 0 15 30 0 15 31 0 12 31 0 16 33 0 17 33 0 16 32 0 18 32 0 18 34 0 19 34 0 19 35 0 17 35 0 21 36 0 20 36 0 21 37 0 22 37 0 22 38 0 23 38 0 23 39 0 20 39 0;
	setAttr ".fc[0:75]" -type "polyFaces"  
		f 3 0 1 -3
		mu 0 3 0 1 3 
		f 3 -2 3 4
		mu 0 3 3 1 2 
		f 3 5 6 -8
		mu 0 3 4 5 7 
		f 3 -7 8 -10
		mu 0 3 7 5 6 
		f 3 10 11 -13
		mu 0 3 8 9 11 
		f 3 -12 13 14
		mu 0 3 11 9 10 
		f 3 15 -17 17
		mu 0 3 12 13 15 
		f 3 16 -19 -20
		mu 0 3 15 13 14 
		f 3 -21 21 -23
		mu 0 3 16 17 19 
		f 3 -22 23 24
		mu 0 3 19 17 18 
		f 3 25 26 -28
		mu 0 3 20 21 23 
		f 3 -27 28 29
		mu 0 3 23 21 22 
		f 3 19 30 -32
		mu 0 3 24 25 27 
		f 3 -31 32 -34
		mu 0 3 27 25 26 
		f 3 34 35 -33
		mu 0 3 25 28 26 
		f 3 -36 36 -38
		mu 0 3 26 28 29 
		f 3 -6 38 -37
		mu 0 3 28 30 29 
		f 3 -39 39 -41
		mu 0 3 29 30 31 
		f 3 -42 42 -40
		mu 0 3 30 24 31 
		f 3 -43 31 43
		mu 0 3 31 24 27 
		f 3 9 44 -46
		mu 0 3 32 33 35 
		f 3 -45 46 -48
		mu 0 3 35 33 34 
		f 3 48 49 -47
		mu 0 3 33 36 34 
		f 3 -50 50 -52
		mu 0 3 34 36 37 
		f 3 -16 52 -51
		mu 0 3 36 38 37 
		f 3 -53 53 -55
		mu 0 3 37 38 39 
		f 3 -56 56 -54
		mu 0 3 38 32 39 
		f 3 -57 45 57
		mu 0 3 39 32 35 
		f 3 18 58 -60
		mu 0 3 40 41 43 
		f 3 -59 60 61
		mu 0 3 43 41 42 
		f 3 -49 62 -61
		mu 0 3 41 44 42 
		f 3 -63 63 -65
		mu 0 3 42 44 45 
		f 3 -9 65 -64
		mu 0 3 44 46 45 
		f 3 -66 66 -68
		mu 0 3 45 46 47 
		f 3 -35 68 -67
		mu 0 3 46 40 47 
		f 3 -69 59 69
		mu 0 3 47 40 43 
		f 3 -18 70 -72
		mu 0 3 48 49 51 
		f 3 -71 72 -74
		mu 0 3 51 49 50 
		f 3 41 74 -73
		mu 0 3 49 52 50 
		f 3 -75 75 -77
		mu 0 3 50 52 53 
		f 3 7 77 -76
		mu 0 3 52 54 53 
		f 3 -78 78 -80
		mu 0 3 53 54 55 
		f 3 55 80 -79
		mu 0 3 54 48 55 
		f 3 -81 71 81
		mu 0 3 55 48 51 
		f 3 33 82 -84
		mu 0 3 56 57 59 
		f 3 -83 84 -1
		mu 0 3 59 57 58 
		f 3 37 85 -85
		mu 0 3 60 61 63 
		f 3 -86 86 -4
		mu 0 3 63 61 62 
		f 3 40 87 -87
		mu 0 3 64 65 67 
		f 3 -88 88 -5
		mu 0 3 67 65 66 
		f 3 -44 89 -89
		mu 0 3 68 69 71 
		f 3 -90 83 2
		mu 0 3 71 69 70 
		f 3 47 90 -92
		mu 0 3 72 73 75 
		f 3 -91 92 -11
		mu 0 3 75 73 74 
		f 3 51 93 -93
		mu 0 3 76 77 79 
		f 3 -94 94 -14
		mu 0 3 79 77 78 
		f 3 54 95 -95
		mu 0 3 80 81 83 
		f 3 -96 96 -15
		mu 0 3 83 81 82 
		f 3 -58 97 -97
		mu 0 3 84 85 87 
		f 3 -98 91 12
		mu 0 3 87 85 86 
		f 3 -62 98 -100
		mu 0 3 88 89 91 
		f 3 -99 100 20
		mu 0 3 91 89 90 
		f 3 64 101 -101
		mu 0 3 92 93 95 
		f 3 -102 102 -24
		mu 0 3 95 93 94 
		f 3 67 103 -103
		mu 0 3 96 97 99 
		f 3 -104 104 -25
		mu 0 3 99 97 98 
		f 3 -70 105 -105
		mu 0 3 100 101 103 
		f 3 -106 99 22
		mu 0 3 103 101 102 
		f 3 73 106 -108
		mu 0 3 104 105 107 
		f 3 -107 108 -26
		mu 0 3 107 105 106 
		f 3 76 109 -109
		mu 0 3 108 109 111 
		f 3 -110 110 -29
		mu 0 3 111 109 110 
		f 3 79 111 -111
		mu 0 3 112 113 115 
		f 3 -112 112 -30
		mu 0 3 115 113 114 
		f 3 -82 113 -113
		mu 0 3 116 117 119 
		f 3 -114 107 27
		mu 0 3 119 117 118;
createNode mesh -n "pPyramidShape1" -p "|lamp|pPyramid1";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pPyramidShape1";
	setAttr ".vt[0:4]" 0.243766 0.262807 0.075059 -0.243766 0.262807 0.075059 -0.243766 0.262807 0.562591 0.243766 0.262807 0.562591 0.000000 0.335984 0.318825;
	setAttr ".n[0:17]" 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.957775 -0.287518 0.000000 0.957775 -0.287518 0.000000 0.957775 -0.287518 -0.287518 0.957775 0.000000 -0.287518 0.957775 0.000000 -0.287518 0.957775 0.000000 0.000000 0.957775 0.287518 0.000000 0.957775 0.287518 0.000000 0.957775 0.287518 0.287518 0.957775 0.000000 0.287518 0.957775 0.000000 0.287518 0.957775 0.000000;
	setAttr ".usz" 1.000000;
	setAttr ".uvst[0].uvsn" -type "string" "pPyramidShape1-pPyramidShape1-pPyramidShape1-map1";
	setAttr ".cuvs" -type "string" "pPyramidShape1-pPyramidShape1-pPyramidShape1-map1";
	setAttr ".uvst[0].uvsp[0:13]" 0.314057 0.001880 0.626122 0.313945 0.314057 0.626010 0.001992 0.313945 0.945712 0.313945 0.945712 0.626010 0.633647 0.313945 0.945712 0.001880 0.685943 0.942066 0.685943 0.630001 0.998008 0.942066 0.367743 0.630001 0.679808 0.942066 0.367743 0.942066;
	setAttr ".ed[0:8]" 0 3 0 1 3 0 0 1 0 2 3 0 1 2 0 1 4 0 0 4 0 2 4 0 3 4 0;
	setAttr ".fc[0:5]" -type "polyFaces"  
		f 3 0 -2 -3
		mu 0 3 0 1 3 
		f 3 1 -4 -5
		mu 0 3 3 1 2 
		f 3 2 5 -7
		mu 0 3 4 5 6 
		f 3 4 7 -6
		mu 0 3 8 9 10 
		f 3 3 8 -8
		mu 0 3 11 12 13 
		f 3 -1 6 -9
		mu 0 3 7 4 6;
createNode mesh -n "pCubeShape87" -p "|lamp|pCube87";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCubeShape87";
	setAttr ".vt[0:7]" -0.166891 0.128663 0.152842 -0.166891 0.102019 0.152764 -0.166891 0.127687 0.486622 -0.166891 0.101042 0.486544 0.166891 0.127687 0.486622 0.166891 0.101042 0.486544 0.166891 0.128663 0.152842 0.166891 0.102019 0.152764;
	setAttr ".n[0:35]" -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 -0.002925 0.999996 0.000000 -0.002925 0.999996 0.000000 -0.002925 0.999996 0.000000 -0.002925 0.999996 0.000000 -0.002925 0.999996 0.000000 -0.002925 0.999996 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 0.002925 -0.999996 0.000000 0.002925 -0.999996 0.000000 0.002925 -0.999996 0.000000 0.002925 -0.999996 0.000000 0.002925 -0.999996 0.000000 0.002925 -0.999996 0.000000 -0.999996 -0.002925 0.000000 -0.999996 -0.002925 0.000000 -0.999996 -0.002925 0.000000 -0.999996 -0.002925 0.000000 -0.999996 -0.002925 0.000000 -0.999996 -0.002925 0.000000 0.999996 0.002925 0.000000 0.999996 0.002925 0.000000 0.999996 0.002925 0.000000 0.999996 0.002925 0.000000 0.999996 0.002925 0.000000 0.999996 0.002925;
	setAttr ".usz" 1.000000;
	setAttr ".uvst[0].uvsn" -type "string" "pCubeShape87-pCubeShape87-pCubeShape87-map1";
	setAttr ".cuvs" -type "string" "pCubeShape87-pCubeShape87-pCubeShape87-map1";
	setAttr ".uvst[0].uvsp[0:23]" 0.001890 0.001992 0.331371 0.001992 0.331371 0.331472 0.001890 0.331472 0.338705 0.001992 0.668185 0.001992 0.668185 0.331472 0.338705 0.331472 0.617659 0.335260 0.947139 0.335260 0.947139 0.664740 0.617659 0.664740 0.282356 0.335260 0.611836 0.335260 0.611836 0.664740 0.282356 0.664740 0.001890 0.668528 0.331371 0.668528 0.331371 0.998008 0.001890 0.998008 0.338705 0.668528 0.668185 0.668528 0.668185 0.998008 0.338705 0.998008;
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
createNode mesh -n "pCubeShape88" -p "|lamp|pCube88";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCubeShape88";
	setAttr ".vt[0:7]" -0.018653 0.264026 0.017592 -0.018653 0.264026 0.204989 -0.018653 0.298899 0.017592 -0.018653 0.298899 0.204989 0.018653 0.298899 0.017592 0.018653 0.298899 0.204989 0.018653 0.264026 0.017592 0.018653 0.264026 0.204989;
	setAttr ".n[0:35]" -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000;
	setAttr ".usz" 1.000000;
	setAttr ".uvst[0].uvsn" -type "string" "pCubeShape88-pCubeShape88-pCubeShape88-map1";
	setAttr ".cuvs" -type "string" "pCubeShape88-pCubeShape88-pCubeShape88-map1";
	setAttr ".uvst[0].uvsp[0:23]" 0.001890 0.001992 0.331371 0.001992 0.331371 0.331472 0.001890 0.331472 0.338705 0.001992 0.668185 0.001992 0.668185 0.331472 0.338705 0.331472 0.617659 0.335260 0.947139 0.335260 0.947139 0.664740 0.617659 0.664740 0.282356 0.335260 0.611836 0.335260 0.611836 0.664740 0.282356 0.664740 0.001890 0.668528 0.331371 0.668528 0.331371 0.998008 0.001890 0.998008 0.338705 0.668528 0.668185 0.668528 0.668185 0.998008 0.338705 0.998008;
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
createNode mesh -n "pCubeShape89" -p "|lamp|pCube89";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCubeShape89";
	setAttr ".vt[0:7]" -0.018653 0.097416 0.017592 -0.018653 0.097416 0.204989 -0.018653 0.132289 0.017592 -0.018653 0.132289 0.204989 0.018653 0.132289 0.017592 0.018653 0.132289 0.204989 0.018653 0.097416 0.017592 0.018653 0.097416 0.204989;
	setAttr ".n[0:35]" -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000;
	setAttr ".usz" 1.000000;
	setAttr ".uvst[0].uvsn" -type "string" "pCubeShape89-pCubeShape89-pCubeShape89-map1";
	setAttr ".cuvs" -type "string" "pCubeShape89-pCubeShape89-pCubeShape89-map1";
	setAttr ".uvst[0].uvsp[0:23]" 0.001890 0.001992 0.331371 0.001992 0.331371 0.331472 0.001890 0.331472 0.338705 0.001992 0.668185 0.001992 0.668185 0.331472 0.338705 0.331472 0.617659 0.335260 0.947139 0.335260 0.947139 0.664740 0.617659 0.664740 0.282356 0.335260 0.611836 0.335260 0.611836 0.664740 0.282356 0.664740 0.001890 0.668528 0.331371 0.668528 0.331371 0.998008 0.001890 0.998008 0.338705 0.668528 0.668185 0.668528 0.668185 0.998008 0.338705 0.998008;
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
connectAttr "lambert1_1SG.msg" "materialInfo_1.sg";
connectAttr "lambert1_1SG.pa" ":renderPartition.st" -na;
connectAttr "lambert1_1.oc" "lambert1_1SG.ss";
connectAttr "lambert1_1.msg" "materialInfo_1.m";
connectAttr "lambert2SG.msg" "materialInfo_2.sg";
connectAttr "lambert2SG.pa" ":renderPartition.st" -na;
connectAttr "lambert2.oc" "lambert2SG.ss";
connectAttr "lambert2.msg" "materialInfo_2.m";
connectAttr "lambert3SG.msg" "materialInfo_3.sg";
connectAttr "lambert3SG.pa" ":renderPartition.st" -na;
connectAttr "lambert3.oc" "lambert3SG.ss";
connectAttr "lambert3.msg" "materialInfo_3.m";
connectAttr "lambert4SG.msg" "materialInfo_4.sg";
connectAttr "lambert4SG.pa" ":renderPartition.st" -na;
connectAttr "lambert4.oc" "lambert4SG.ss";
connectAttr "lambert4.msg" "materialInfo_4.m";
connectAttr "lambert5SG.msg" "materialInfo_5.sg";
connectAttr "lambert5SG.pa" ":renderPartition.st" -na;
connectAttr "lambert5.oc" "lambert5SG.ss";
connectAttr "lambert5.msg" "materialInfo_5.m";
connectAttr "lambert6SG.msg" "materialInfo_6.sg";
connectAttr "lambert6SG.pa" ":renderPartition.st" -na;
connectAttr "lambert6.oc" "lambert6SG.ss";
connectAttr "lambert6.msg" "materialInfo_6.m";
connectAttr "lambert7SG.msg" "materialInfo_7.sg";
connectAttr "lambert7SG.pa" ":renderPartition.st" -na;
connectAttr "lambert7.oc" "lambert7SG.ss";
connectAttr "lambert7.msg" "materialInfo_7.m";
connectAttr "|lamp|pCube85|pCubeShape85.iog" "lambert2SG.dsm" -na;
connectAttr "|lamp|pCube86|pCubeShape86.iog" "lambert3SG.dsm" -na;
connectAttr "|lamp|pPyramid1|pPyramidShape1.iog" "lambert4SG.dsm" -na;
connectAttr "|lamp|pCube87|pCubeShape87.iog" "lambert5SG.dsm" -na;
connectAttr "|lamp|pCube88|pCubeShape88.iog" "lambert6SG.dsm" -na;
connectAttr "|lamp|pCube89|pCubeShape89.iog" "lambert7SG.dsm" -na;
connectAttr "lambert1_1.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert2.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert3.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert4.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert5.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert6.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert7.msg" ":defaultShaderList1.s" -na;
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[0].llnk";
connectAttr "lambert1_1SG.msg" "lightLinker1.lnk[0].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[0].sllk";
connectAttr "lambert1_1SG.msg" "lightLinker1.slnk[0].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[1].llnk";
connectAttr "lambert2SG.msg" "lightLinker1.lnk[1].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[1].sllk";
connectAttr "lambert2SG.msg" "lightLinker1.slnk[1].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[2].llnk";
connectAttr "lambert3SG.msg" "lightLinker1.lnk[2].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[2].sllk";
connectAttr "lambert3SG.msg" "lightLinker1.slnk[2].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[3].llnk";
connectAttr "lambert4SG.msg" "lightLinker1.lnk[3].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[3].sllk";
connectAttr "lambert4SG.msg" "lightLinker1.slnk[3].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[4].llnk";
connectAttr "lambert5SG.msg" "lightLinker1.lnk[4].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[4].sllk";
connectAttr "lambert5SG.msg" "lightLinker1.slnk[4].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[5].llnk";
connectAttr "lambert6SG.msg" "lightLinker1.lnk[5].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[5].sllk";
connectAttr "lambert6SG.msg" "lightLinker1.slnk[5].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[6].llnk";
connectAttr "lambert7SG.msg" "lightLinker1.lnk[6].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[6].sllk";
connectAttr "lambert7SG.msg" "lightLinker1.slnk[6].solk";
connectAttr "defaultLightSet.msg" "lightLinker1.lnk[7].llnk";
connectAttr ":initialShadingGroup.msg" "lightLinker1.lnk[7].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[7].sllk";
connectAttr ":initialShadingGroup.msg" "lightLinker1.slnk[7].solk";
connectAttr "lightLinker1.msg" ":lightList1.ln[0]";
connectAttr "place2dTexture_1.o" "planter_initialShadingGroup_pCube85_fnbake1.uv";
connectAttr "place2dTexture_1.ofs" "planter_initialShadingGroup_pCube85_fnbake1.fs";
connectAttr "place2dTexture_1.vt1" "planter_initialShadingGroup_pCube85_fnbake1.vt1";
connectAttr "place2dTexture_1.vt2" "planter_initialShadingGroup_pCube85_fnbake1.vt2";
connectAttr "place2dTexture_1.vt3" "planter_initialShadingGroup_pCube85_fnbake1.vt3";
connectAttr "place2dTexture_1.vc1" "planter_initialShadingGroup_pCube85_fnbake1.vc1";
connectAttr "place2dTexture_1.of" "planter_initialShadingGroup_pCube85_fnbake1.of";
connectAttr "place2dTexture_1.s" "planter_initialShadingGroup_pCube85_fnbake1.s";
connectAttr "place2dTexture_1.c" "planter_initialShadingGroup_pCube85_fnbake1.c";
connectAttr "place2dTexture_1.tf" "planter_initialShadingGroup_pCube85_fnbake1.tf";
connectAttr "place2dTexture_1.mu" "planter_initialShadingGroup_pCube85_fnbake1.mu";
connectAttr "place2dTexture_1.mv" "planter_initialShadingGroup_pCube85_fnbake1.mv";
connectAttr "place2dTexture_1.wu" "planter_initialShadingGroup_pCube85_fnbake1.wu";
connectAttr "place2dTexture_1.wv" "planter_initialShadingGroup_pCube85_fnbake1.wv";
connectAttr "place2dTexture_1.n" "planter_initialShadingGroup_pCube85_fnbake1.n";
connectAttr "place2dTexture_1.r" "planter_initialShadingGroup_pCube85_fnbake1.ro";
connectAttr "place2dTexture_1.re" "planter_initialShadingGroup_pCube85_fnbake1.re";
connectAttr "place2dTexture_2.o" "planter_initialShadingGroup_pCube86_fnbake1.uv";
connectAttr "place2dTexture_2.ofs" "planter_initialShadingGroup_pCube86_fnbake1.fs";
connectAttr "place2dTexture_2.vt1" "planter_initialShadingGroup_pCube86_fnbake1.vt1";
connectAttr "place2dTexture_2.vt2" "planter_initialShadingGroup_pCube86_fnbake1.vt2";
connectAttr "place2dTexture_2.vt3" "planter_initialShadingGroup_pCube86_fnbake1.vt3";
connectAttr "place2dTexture_2.vc1" "planter_initialShadingGroup_pCube86_fnbake1.vc1";
connectAttr "place2dTexture_2.of" "planter_initialShadingGroup_pCube86_fnbake1.of";
connectAttr "place2dTexture_2.s" "planter_initialShadingGroup_pCube86_fnbake1.s";
connectAttr "place2dTexture_2.c" "planter_initialShadingGroup_pCube86_fnbake1.c";
connectAttr "place2dTexture_2.tf" "planter_initialShadingGroup_pCube86_fnbake1.tf";
connectAttr "place2dTexture_2.mu" "planter_initialShadingGroup_pCube86_fnbake1.mu";
connectAttr "place2dTexture_2.mv" "planter_initialShadingGroup_pCube86_fnbake1.mv";
connectAttr "place2dTexture_2.wu" "planter_initialShadingGroup_pCube86_fnbake1.wu";
connectAttr "place2dTexture_2.wv" "planter_initialShadingGroup_pCube86_fnbake1.wv";
connectAttr "place2dTexture_2.n" "planter_initialShadingGroup_pCube86_fnbake1.n";
connectAttr "place2dTexture_2.r" "planter_initialShadingGroup_pCube86_fnbake1.ro";
connectAttr "place2dTexture_2.re" "planter_initialShadingGroup_pCube86_fnbake1.re";
connectAttr "place2dTexture_3.o" "planter_initialShadingGroup_pPyramid1_fnbake1.uv";
connectAttr "place2dTexture_3.ofs" "planter_initialShadingGroup_pPyramid1_fnbake1.fs";
connectAttr "place2dTexture_3.vt1" "planter_initialShadingGroup_pPyramid1_fnbake1.vt1";
connectAttr "place2dTexture_3.vt2" "planter_initialShadingGroup_pPyramid1_fnbake1.vt2";
connectAttr "place2dTexture_3.vt3" "planter_initialShadingGroup_pPyramid1_fnbake1.vt3";
connectAttr "place2dTexture_3.vc1" "planter_initialShadingGroup_pPyramid1_fnbake1.vc1";
connectAttr "place2dTexture_3.of" "planter_initialShadingGroup_pPyramid1_fnbake1.of";
connectAttr "place2dTexture_3.s" "planter_initialShadingGroup_pPyramid1_fnbake1.s";
connectAttr "place2dTexture_3.c" "planter_initialShadingGroup_pPyramid1_fnbake1.c";
connectAttr "place2dTexture_3.tf" "planter_initialShadingGroup_pPyramid1_fnbake1.tf";
connectAttr "place2dTexture_3.mu" "planter_initialShadingGroup_pPyramid1_fnbake1.mu";
connectAttr "place2dTexture_3.mv" "planter_initialShadingGroup_pPyramid1_fnbake1.mv";
connectAttr "place2dTexture_3.wu" "planter_initialShadingGroup_pPyramid1_fnbake1.wu";
connectAttr "place2dTexture_3.wv" "planter_initialShadingGroup_pPyramid1_fnbake1.wv";
connectAttr "place2dTexture_3.n" "planter_initialShadingGroup_pPyramid1_fnbake1.n";
connectAttr "place2dTexture_3.r" "planter_initialShadingGroup_pPyramid1_fnbake1.ro";
connectAttr "place2dTexture_3.re" "planter_initialShadingGroup_pPyramid1_fnbake1.re";
connectAttr "place2dTexture_4.o" "planter_initialShadingGroup_pCube87_fnbake1.uv";
connectAttr "place2dTexture_4.ofs" "planter_initialShadingGroup_pCube87_fnbake1.fs";
connectAttr "place2dTexture_4.vt1" "planter_initialShadingGroup_pCube87_fnbake1.vt1";
connectAttr "place2dTexture_4.vt2" "planter_initialShadingGroup_pCube87_fnbake1.vt2";
connectAttr "place2dTexture_4.vt3" "planter_initialShadingGroup_pCube87_fnbake1.vt3";
connectAttr "place2dTexture_4.vc1" "planter_initialShadingGroup_pCube87_fnbake1.vc1";
connectAttr "place2dTexture_4.of" "planter_initialShadingGroup_pCube87_fnbake1.of";
connectAttr "place2dTexture_4.s" "planter_initialShadingGroup_pCube87_fnbake1.s";
connectAttr "place2dTexture_4.c" "planter_initialShadingGroup_pCube87_fnbake1.c";
connectAttr "place2dTexture_4.tf" "planter_initialShadingGroup_pCube87_fnbake1.tf";
connectAttr "place2dTexture_4.mu" "planter_initialShadingGroup_pCube87_fnbake1.mu";
connectAttr "place2dTexture_4.mv" "planter_initialShadingGroup_pCube87_fnbake1.mv";
connectAttr "place2dTexture_4.wu" "planter_initialShadingGroup_pCube87_fnbake1.wu";
connectAttr "place2dTexture_4.wv" "planter_initialShadingGroup_pCube87_fnbake1.wv";
connectAttr "place2dTexture_4.n" "planter_initialShadingGroup_pCube87_fnbake1.n";
connectAttr "place2dTexture_4.r" "planter_initialShadingGroup_pCube87_fnbake1.ro";
connectAttr "place2dTexture_4.re" "planter_initialShadingGroup_pCube87_fnbake1.re";
connectAttr "place2dTexture_5.o" "planter_initialShadingGroup_pCube88_fnbake1.uv";
connectAttr "place2dTexture_5.ofs" "planter_initialShadingGroup_pCube88_fnbake1.fs";
connectAttr "place2dTexture_5.vt1" "planter_initialShadingGroup_pCube88_fnbake1.vt1";
connectAttr "place2dTexture_5.vt2" "planter_initialShadingGroup_pCube88_fnbake1.vt2";
connectAttr "place2dTexture_5.vt3" "planter_initialShadingGroup_pCube88_fnbake1.vt3";
connectAttr "place2dTexture_5.vc1" "planter_initialShadingGroup_pCube88_fnbake1.vc1";
connectAttr "place2dTexture_5.of" "planter_initialShadingGroup_pCube88_fnbake1.of";
connectAttr "place2dTexture_5.s" "planter_initialShadingGroup_pCube88_fnbake1.s";
connectAttr "place2dTexture_5.c" "planter_initialShadingGroup_pCube88_fnbake1.c";
connectAttr "place2dTexture_5.tf" "planter_initialShadingGroup_pCube88_fnbake1.tf";
connectAttr "place2dTexture_5.mu" "planter_initialShadingGroup_pCube88_fnbake1.mu";
connectAttr "place2dTexture_5.mv" "planter_initialShadingGroup_pCube88_fnbake1.mv";
connectAttr "place2dTexture_5.wu" "planter_initialShadingGroup_pCube88_fnbake1.wu";
connectAttr "place2dTexture_5.wv" "planter_initialShadingGroup_pCube88_fnbake1.wv";
connectAttr "place2dTexture_5.n" "planter_initialShadingGroup_pCube88_fnbake1.n";
connectAttr "place2dTexture_5.r" "planter_initialShadingGroup_pCube88_fnbake1.ro";
connectAttr "place2dTexture_5.re" "planter_initialShadingGroup_pCube88_fnbake1.re";
connectAttr "place2dTexture_6.o" "planter_initialShadingGroup_pCube89_fnbake1.uv";
connectAttr "place2dTexture_6.ofs" "planter_initialShadingGroup_pCube89_fnbake1.fs";
connectAttr "place2dTexture_6.vt1" "planter_initialShadingGroup_pCube89_fnbake1.vt1";
connectAttr "place2dTexture_6.vt2" "planter_initialShadingGroup_pCube89_fnbake1.vt2";
connectAttr "place2dTexture_6.vt3" "planter_initialShadingGroup_pCube89_fnbake1.vt3";
connectAttr "place2dTexture_6.vc1" "planter_initialShadingGroup_pCube89_fnbake1.vc1";
connectAttr "place2dTexture_6.of" "planter_initialShadingGroup_pCube89_fnbake1.of";
connectAttr "place2dTexture_6.s" "planter_initialShadingGroup_pCube89_fnbake1.s";
connectAttr "place2dTexture_6.c" "planter_initialShadingGroup_pCube89_fnbake1.c";
connectAttr "place2dTexture_6.tf" "planter_initialShadingGroup_pCube89_fnbake1.tf";
connectAttr "place2dTexture_6.mu" "planter_initialShadingGroup_pCube89_fnbake1.mu";
connectAttr "place2dTexture_6.mv" "planter_initialShadingGroup_pCube89_fnbake1.mv";
connectAttr "place2dTexture_6.wu" "planter_initialShadingGroup_pCube89_fnbake1.wu";
connectAttr "place2dTexture_6.wv" "planter_initialShadingGroup_pCube89_fnbake1.wv";
connectAttr "place2dTexture_6.n" "planter_initialShadingGroup_pCube89_fnbake1.n";
connectAttr "place2dTexture_6.r" "planter_initialShadingGroup_pCube89_fnbake1.ro";
connectAttr "place2dTexture_6.re" "planter_initialShadingGroup_pCube89_fnbake1.re";
connectAttr "planter_initialShadingGroup_pCube85_fnbake1.msg" ":defaultTextureList1.tx" -na;
connectAttr "planter_initialShadingGroup_pCube85_fnbake1.oc" "lambert2.ic";
connectAttr "planter_initialShadingGroup_pCube85_fnbake1.msg" "materialInfo_2.t" -na;
connectAttr "planter_initialShadingGroup_pCube86_fnbake1.msg" ":defaultTextureList1.tx" -na;
connectAttr "planter_initialShadingGroup_pCube86_fnbake1.oc" "lambert3.ic";
connectAttr "planter_initialShadingGroup_pCube86_fnbake1.msg" "materialInfo_3.t" -na;
connectAttr "planter_initialShadingGroup_pPyramid1_fnbake1.msg" ":defaultTextureList1.tx" -na;
connectAttr "planter_initialShadingGroup_pPyramid1_fnbake1.oc" "lambert4.ic";
connectAttr "planter_initialShadingGroup_pPyramid1_fnbake1.msg" "materialInfo_4.t" -na;
connectAttr "planter_initialShadingGroup_pCube87_fnbake1.msg" ":defaultTextureList1.tx" -na;
connectAttr "planter_initialShadingGroup_pCube87_fnbake1.oc" "lambert5.ic";
connectAttr "planter_initialShadingGroup_pCube87_fnbake1.msg" "materialInfo_5.t" -na;
connectAttr "planter_initialShadingGroup_pCube88_fnbake1.msg" ":defaultTextureList1.tx" -na;
connectAttr "planter_initialShadingGroup_pCube88_fnbake1.oc" "lambert6.ic";
connectAttr "planter_initialShadingGroup_pCube88_fnbake1.msg" "materialInfo_6.t" -na;
connectAttr "planter_initialShadingGroup_pCube89_fnbake1.msg" ":defaultTextureList1.tx" -na;
connectAttr "planter_initialShadingGroup_pCube89_fnbake1.oc" "lambert7.ic";
connectAttr "planter_initialShadingGroup_pCube89_fnbake1.msg" "materialInfo_7.t" -na;
