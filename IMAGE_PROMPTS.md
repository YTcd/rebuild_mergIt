# 이미지 생성 프롬프트

[TODO.md](TODO.md)의 3번 아트 에셋을 만들기 위한 프롬프트. 각 프롬프트는 그대로 붙여 넣어 쓸 수 있게 영어로, 500자 이내로 썼다. 그림체는 기존 아이템(`Assets/Sprites/*_01~05.png`)에 맞췄다: 광택 있는 귀여운 카툰, 부드러운 음영, 어두운 외곽선.

생성 후 처리:

- 바닥 타일과 목표 타일은 74x74로 줄여 쓴다 (현재 `cell_bg_basic.png`와 같은 크기).
- 보드 프레임, 패널, 버튼은 Sprite Editor에서 9-slice 테두리를 지정한다.
- 이미지 안에 글자를 넣지 않는다. 버튼 문구와 숫자는 TMP로 표시한다.

---

## 컨셉 1. `golden_tree` (자라는 황금 열매 나무)

### 배경 `golden_tree_bg.png`

```
2D casual mobile merge game background, 2048x2048 square, enchanted sunny forest clearing with soft bokeh sunbeams, fresh green and warm gold palette, cute glossy cartoon style with soft gradients. Low contrast and slightly blurred so a puzzle board placed in the center stays readable. Keep the center calm and empty. No characters, no text.
```

### 바닥 타일 `golden_tree_floor.png`

```
Single square floor tile for a 9x9 merge puzzle board, top-down view, soft mossy grass with tiny clovers and faint gold speckles, subtle rounded inner bevel, low detail so items on top stand out, even flat lighting, seamless edges, 512x512, cute cartoon style matching a glossy mobile game. No frame, no text.
```

### 목표 타일 `golden_tree_goal.png`

```
Square goal slot tile for a merge puzzle board, top-down view, small wooden planter frame with golden leaf ornaments and a softly glowing gold rim, empty recessed center for a target item, clearly more special than a plain grass tile, 512x512, transparent background, cute glossy cartoon style, clean dark brown outline. No text.
```

### 보드 프레임 `golden_tree_frame.png`

```
9-slice frame for a square puzzle board, top-down view, carved wooden border wrapped in green vines with small golden fruits at the four corners, straight uniform edges for stretching, hollow transparent center, 1024x1024, transparent background, cute glossy cartoon style, clean dark brown outline. No text.
```

## 컨셉 2. `mimic` (보물상자 몬스터 던전)

### 배경 `mimic_bg.png`

```
2D casual mobile merge game background, 2048x2048 square, cute dungeon treasure vault with torch-lit stone walls, piles of gold coins and closed chests in the dim corners, warm orange torchlight and deep purple shadows, cute glossy cartoon style. Low contrast and slightly blurred so a puzzle board in the center stays readable. Calm empty center. No characters, no text.
```

### 바닥 타일 `mimic_floor.png`

```
Single square floor tile for a 9x9 merge puzzle board, top-down view, worn dungeon flagstone in dark grey-purple with faint cracks and a few tiny gold coin glints, subtle rounded inner bevel, low detail so items on top stand out, even flat lighting, seamless edges, 512x512, cute cartoon style matching a glossy mobile game. No frame, no text.
```

### 목표 타일 `mimic_goal.png`

```
Square goal slot tile for a merge puzzle board, top-down view, ornate treasure pedestal plate with iron bands, golden lock ornaments and small red gems at the corners, softly glowing gold rim, empty recessed center for a target item, 512x512, transparent background, cute glossy cartoon style, clean dark brown outline. No text.
```

### 보드 프레임 `mimic_frame.png`

```
9-slice frame for a square puzzle board, top-down view, dark wood and riveted iron border with short chains and small gold-trimmed treasure chest corners, straight uniform edges for stretching, hollow transparent center, 1024x1024, transparent background, cute glossy cartoon style, clean dark brown outline. No text.
```

## 컨셉 3. `teacup_ghost` (귀여운 유령 티파티)

### 배경 `teacup_ghost_bg.png`

```
2D casual mobile merge game background, 2048x2048 square, cozy haunted tea room at night, pastel lavender walls, warm candlelight, lace curtains and a few floating teapots, soft mint and coral accents, cute not scary, glossy cartoon style. Low contrast and slightly blurred so a puzzle board in the center stays readable. Calm empty center. No characters, no text.
```

### 바닥 타일 `teacup_ghost_floor.png`

```
Single square floor tile for a 9x9 merge puzzle board, top-down view, pastel tablecloth pattern in lavender and cream with tiny lace dots, subtle rounded inner bevel, low detail so items on top stand out, even flat lighting, seamless edges, 512x512, cute cartoon style matching a glossy mobile game. No frame, no text.
```

### 목표 타일 `teacup_ghost_goal.png`

```
Square goal slot tile for a merge puzzle board, top-down view, round porcelain saucer plate with a coral rim, thin gold filigree and tiny cute ghost motifs, softly glowing pastel light, empty center for a target item, 512x512, transparent background, cute glossy cartoon style, clean dark brown outline. No text.
```

### 보드 프레임 `teacup_ghost_frame.png`

```
9-slice frame for a square puzzle board, top-down view, white porcelain border with lace trim, coral and gold accents and tiny teacups at the four corners, straight uniform edges for stretching, hollow transparent center, 1024x1024, transparent background, cute glossy cartoon style, clean dark brown outline. No text.
```

## 공통 UI

### chip `chip.png`

```
Single game currency chip icon for a mobile merge game, round poker-style chip in gold and red with a white star emblem in the center and notched edge stripes, glossy highlight, front view slightly tilted, 256x256, transparent background, cute glossy cartoon style, clean dark brown outline. No text.
```

### chip 카운터 패널 `chip_counter_panel.png`

```
Horizontal rounded pill-shaped HUD panel for a currency counter in a mobile game, dark translucent navy fill with a thin gold rim, a round slot on the left for a chip icon, empty space on the right for numbers, 9-slice friendly straight middle, 512x160, transparent background, glossy cartoon style. No text, no numbers.
```

### 체크 표시 `goal_check.png`

```
Round badge with a big white check mark, bright green glossy fill with a lighter top highlight and a thin gold rim, slight pop-out 3D feel, 256x256, transparent background, cute glossy cartoon style for a mobile merge game, clean dark brown outline. No text.
```

### Collect 버튼 `collect_button.png`

```
Rounded rectangle game button, bright green glossy fill with a lighter top highlight, thin gold border and soft drop shadow, blank face with no label, 9-slice friendly with plain straight middle, 512x192, transparent background, cute glossy cartoon style for a mobile merge game, clean dark brown outline. No text.
```

### 기본 버튼 `button_9slice.png`

```
Rounded rectangle game button, warm orange glossy fill with a lighter top highlight, thin dark brown outline and soft drop shadow, blank face with no label, 9-slice friendly with plain straight middle, 512x192, transparent background, cute glossy cartoon style for a mobile merge game. No text.
```
