-- 1. 데이터베이스 생성 (이름: addranking)
CREATE DATABASE IF NOT EXISTS addranking;
USE addranking;

-- 2. 테이블 생성 (점수 저장용)
CREATE TABLE user_accounts (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    user_id VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP 
);

CREATE TABLE ranking (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    -- user_id를 참조하는 외래 키 추가
    user_account_id INT NOT NULL UNIQUE,
    score INT NOT NULL,
    max_Combo INT NOT NULL,
    last_updated DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    -- 외래 키 제약 조건 추가
    FOREIGN KEY (user_account_id) REFERENCES user_accounts(id)
);


SELECT * FROM user_accounts;
SELECT * FROM ranking;

DROP TABLE ranking;
