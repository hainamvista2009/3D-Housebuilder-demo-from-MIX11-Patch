//Maya ASCII 2011 scene
requires maya "2011";
currentUnit -l centimeter -a degree -t film;
createNode script -n "upAxisScriptNode";
	setAttr ".b" -type "string" "string $currentAxis = `upAxis -q -ax`; if ($currentAxis != \"y\") { upAxis -ax \"y\"; viewSet -home persp; }";
	setAttr ".st" 2;
createNode transform -n "SmallWindow";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "SmallWindow";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "pCube4" -p "|SmallWindow";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCube4";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "pCube8" -p "|SmallWindow";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCube8";
	setAttr ".t" -type "double3" 0.000000 0.000000 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "null0";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "null0";
	setAttr ".t" -type "double3" -1.117826 1.683813 0.000000;
	setAttr ".r" -type "double3" 0.000000 -0.000000 0.000000;
createNode transform -n "null1";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "null1";
	setAttr ".t" -type "double3" 1.131975 1.683813 0.000000;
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
	setAttr ".c" -type "float3" 0.500000 0.500000 0.500000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert2-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert2";
createNode shadingEngine -n "lambert2SG";
createNode materialInfo -n "materialInfo_3";
createNode place2dTexture -n "place2dTexture_1";
createNode lambert -n "lambert3";
	setAttr ".dc" 1.000000;
	setAttr ".c" -type "float3" 0.500000 0.500000 0.500000;
	addAttr -ln "colladaEffectId" -dt "string";
	setAttr .colladaEffectId -type "string" "lambert3-fx";
	addAttr -ln "colladaMaterialId" -dt "string";
	setAttr .colladaMaterialId -type "string" "lambert3";
createNode shadingEngine -n "lambert3SG";
createNode materialInfo -n "materialInfo_4";
createNode place2dTexture -n "place2dTexture_2";
createNode file -n "LWindow_initialShadingGroup_pCube4_fnbake1";
	setAttr ".ftn" -type "string" "./LWindow-initialShadingGroup-pCube4.jpg";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "LWindow_initialShadingGroup_pCube4_fnbake1";
createNode file -n "LWindow_initialShadingGroup_pCube8_fnbake1";
	setAttr ".ftn" -type "string" "./LWindow-initialShadingGroup-pCube8.jpg";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "LWindow_initialShadingGroup_pCube8_fnbake1";
createNode mesh -n "pCubeShape4" -p "|SmallWindow|pCube4";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCubeShape4";
	setAttr ".vt[0:19]" 0.476959 0.792777 -0.003917 0.476959 0.792777 0.055248 0.476959 -0.792778 -0.003917 0.476959 -0.792778 0.055248 -0.476959 -0.792778 -0.003917 -0.476959 -0.792778 0.055248 -0.476959 0.792777 -0.003917 -0.476959 0.792777 0.055248 0.518226 0.834045 -0.003917 0.518226 0.834045 0.055248 0.518226 -0.834045 0.055248 0.518226 -0.834045 -0.003917 -0.518226 -0.834045 0.055248 -0.518226 -0.834045 -0.003917 -0.518226 0.834045 0.055248 -0.518226 0.834045 -0.003917 -0.476959 0.792777 0.014592 0.476959 0.792777 0.014592 -0.476959 -0.792778 0.014592 0.476959 -0.792778 0.014592;
	setAttr ".n[0:107]" 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000;
	setAttr ".usz" 1.000000;
	setAttr ".uvst[0].uvsn" -type "string" "pCubeShape4-pCubeShape4-pCubeShape4-map1";
	setAttr ".cuvs" -type "string" "pCubeShape4-pCubeShape4-pCubeShape4-map1";
	setAttr ".uvst[0].uvsp[0:51]" 0.001938 0.001992 0.325735 0.001992 0.325735 0.342645 0.001938 0.342645 0.001938 0.998008 0.001938 0.674211 0.158725 0.674211 0.158725 0.998008 0.647137 0.346529 0.970935 0.346529 0.970935 0.687182 0.647137 0.687182 0.165191 0.998008 0.165191 0.674211 0.321977 0.674211 0.321977 0.998008 0.496867 0.346529 0.641168 0.346529 0.641168 0.670327 0.496867 0.670327 0.338288 0.010419 0.482590 0.010419 0.482590 0.334218 0.338288 0.334218 0.332046 0.001992 0.488833 0.001992 0.488833 0.342645 0.332046 0.342645 0.501352 0.010419 0.501352 0.334218 0.495109 0.342645 0.495109 0.001992 0.645653 0.334218 0.651896 0.342645 0.645653 0.010419 0.651896 0.001992 0.479940 0.674210 0.624242 0.674210 0.624242 0.896711 0.479940 0.896711 0.490898 0.346529 0.490898 0.670327 0.268398 0.670327 0.268398 0.346529 0.328254 0.674210 0.472555 0.674210 0.472555 0.896711 0.328254 0.896711 0.262429 0.346529 0.262429 0.670327 0.039928 0.670327 0.039928 0.346529;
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
createNode mesh -n "pCubeShape8" -p "|SmallWindow|pCube8";
	addAttr -ln "colladaId" -dt "string";
	setAttr .colladaId -type "string" "pCubeShape8";
	setAttr ".vt[0:19]" 0.522696 0.848450 -0.005994 0.522696 0.848450 0.057325 0.522696 -0.848452 -0.005994 0.522696 -0.848452 0.057325 -0.522696 -0.848452 -0.005994 -0.522696 -0.848452 0.057325 -0.522696 0.848450 -0.005994 -0.522696 0.848450 0.057325 0.567920 0.892615 -0.005994 0.567920 0.892615 0.057325 0.567920 -0.892615 0.057325 0.567920 -0.892615 -0.005994 -0.567920 -0.892615 0.057325 -0.567920 -0.892615 -0.005994 -0.567920 0.892615 0.057325 -0.567920 0.892615 -0.005994 -0.522696 0.848450 0.013814 0.522696 0.848450 0.013814 -0.522696 -0.848452 0.013814 0.522696 -0.848452 0.013814;
	setAttr ".n[0:107]" 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 0.000000 1.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000 -1.000000 0.000000 0.000000;
	setAttr ".usz" 1.000000;
	setAttr ".uvst[0].uvsn" -type "string" "pCubeShape8-pCubeShape8-pCubeShape8-map1";
	setAttr ".cuvs" -type "string" "pCubeShape8-pCubeShape8-pCubeShape8-map1";
	setAttr ".uvst[0].uvsp[0:51]" 0.001938 0.001992 0.325735 0.001992 0.325735 0.342645 0.001938 0.342645 0.001938 0.998008 0.001938 0.674211 0.158725 0.674211 0.158725 0.998008 0.647137 0.346529 0.970935 0.346529 0.970935 0.687182 0.647137 0.687182 0.165191 0.998008 0.165191 0.674211 0.321977 0.674211 0.321977 0.998008 0.496867 0.346529 0.641168 0.346529 0.641168 0.670327 0.496867 0.670327 0.338288 0.010419 0.482590 0.010419 0.482590 0.334218 0.338288 0.334218 0.332046 0.001992 0.488833 0.001992 0.488833 0.342645 0.332046 0.342645 0.501352 0.010419 0.501352 0.334218 0.495109 0.342645 0.495109 0.001992 0.645653 0.334218 0.651896 0.342645 0.645653 0.010419 0.651896 0.001992 0.479940 0.674210 0.624242 0.674210 0.624242 0.896711 0.479940 0.896711 0.490898 0.346529 0.490898 0.670327 0.268398 0.670327 0.268398 0.346529 0.328254 0.674210 0.472555 0.674210 0.472555 0.896711 0.328254 0.896711 0.262429 0.346529 0.262429 0.670327 0.039928 0.670327 0.039928 0.346529;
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
connectAttr "|SmallWindow|pCube4|pCubeShape4.iog" "lambert2SG.dsm" -na;
connectAttr "|SmallWindow|pCube8|pCubeShape8.iog" "lambert3SG.dsm" -na;
connectAttr "lambert1_1.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert1_1_1.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert2.msg" ":defaultShaderList1.s" -na;
connectAttr "lambert3.msg" ":defaultShaderList1.s" -na;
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
connectAttr ":initialShadingGroup.msg" "lightLinker1.lnk[4].olnk";
connectAttr "defaultLightSet.msg" "lightLinker1.slnk[4].sllk";
connectAttr ":initialShadingGroup.msg" "lightLinker1.slnk[4].solk";
connectAttr "lightLinker1.msg" ":lightList1.ln[0]";
connectAttr "place2dTexture_1.o" "LWindow_initialShadingGroup_pCube4_fnbake1.uv";
connectAttr "place2dTexture_1.ofs" "LWindow_initialShadingGroup_pCube4_fnbake1.fs";
connectAttr "place2dTexture_1.vt1" "LWindow_initialShadingGroup_pCube4_fnbake1.vt1";
connectAttr "place2dTexture_1.vt2" "LWindow_initialShadingGroup_pCube4_fnbake1.vt2";
connectAttr "place2dTexture_1.vt3" "LWindow_initialShadingGroup_pCube4_fnbake1.vt3";
connectAttr "place2dTexture_1.vc1" "LWindow_initialShadingGroup_pCube4_fnbake1.vc1";
connectAttr "place2dTexture_1.of" "LWindow_initialShadingGroup_pCube4_fnbake1.of";
connectAttr "place2dTexture_1.s" "LWindow_initialShadingGroup_pCube4_fnbake1.s";
connectAttr "place2dTexture_1.c" "LWindow_initialShadingGroup_pCube4_fnbake1.c";
connectAttr "place2dTexture_1.tf" "LWindow_initialShadingGroup_pCube4_fnbake1.tf";
connectAttr "place2dTexture_1.mu" "LWindow_initialShadingGroup_pCube4_fnbake1.mu";
connectAttr "place2dTexture_1.mv" "LWindow_initialShadingGroup_pCube4_fnbake1.mv";
connectAttr "place2dTexture_1.wu" "LWindow_initialShadingGroup_pCube4_fnbake1.wu";
connectAttr "place2dTexture_1.wv" "LWindow_initialShadingGroup_pCube4_fnbake1.wv";
connectAttr "place2dTexture_1.n" "LWindow_initialShadingGroup_pCube4_fnbake1.n";
connectAttr "place2dTexture_1.r" "LWindow_initialShadingGroup_pCube4_fnbake1.ro";
connectAttr "place2dTexture_1.re" "LWindow_initialShadingGroup_pCube4_fnbake1.re";
connectAttr "place2dTexture_2.o" "LWindow_initialShadingGroup_pCube8_fnbake1.uv";
connectAttr "place2dTexture_2.ofs" "LWindow_initialShadingGroup_pCube8_fnbake1.fs";
connectAttr "place2dTexture_2.vt1" "LWindow_initialShadingGroup_pCube8_fnbake1.vt1";
connectAttr "place2dTexture_2.vt2" "LWindow_initialShadingGroup_pCube8_fnbake1.vt2";
connectAttr "place2dTexture_2.vt3" "LWindow_initialShadingGroup_pCube8_fnbake1.vt3";
connectAttr "place2dTexture_2.vc1" "LWindow_initialShadingGroup_pCube8_fnbake1.vc1";
connectAttr "place2dTexture_2.of" "LWindow_initialShadingGroup_pCube8_fnbake1.of";
connectAttr "place2dTexture_2.s" "LWindow_initialShadingGroup_pCube8_fnbake1.s";
connectAttr "place2dTexture_2.c" "LWindow_initialShadingGroup_pCube8_fnbake1.c";
connectAttr "place2dTexture_2.tf" "LWindow_initialShadingGroup_pCube8_fnbake1.tf";
connectAttr "place2dTexture_2.mu" "LWindow_initialShadingGroup_pCube8_fnbake1.mu";
connectAttr "place2dTexture_2.mv" "LWindow_initialShadingGroup_pCube8_fnbake1.mv";
connectAttr "place2dTexture_2.wu" "LWindow_initialShadingGroup_pCube8_fnbake1.wu";
connectAttr "place2dTexture_2.wv" "LWindow_initialShadingGroup_pCube8_fnbake1.wv";
connectAttr "place2dTexture_2.n" "LWindow_initialShadingGroup_pCube8_fnbake1.n";
connectAttr "place2dTexture_2.r" "LWindow_initialShadingGroup_pCube8_fnbake1.ro";
connectAttr "place2dTexture_2.re" "LWindow_initialShadingGroup_pCube8_fnbake1.re";
connectAttr "LWindow_initialShadingGroup_pCube4_fnbake1.msg" ":defaultTextureList1.tx" -na;
connectAttr "LWindow_initialShadingGroup_pCube4_fnbake1.oc" "lambert2.ic";
connectAttr "LWindow_initialShadingGroup_pCube4_fnbake1.msg" "materialInfo_3.t" -na;
connectAttr "LWindow_initialShadingGroup_pCube8_fnbake1.msg" ":defaultTextureList1.tx" -na;
connectAttr "LWindow_initialShadingGroup_pCube8_fnbake1.oc" "lambert3.ic";
connectAttr "LWindow_initialShadingGroup_pCube8_fnbake1.msg" "materialInfo_4.t" -na;
