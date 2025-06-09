import React, { Component } from 'react';
import { Link } from 'react-router-dom';

import './ColorsSheet.css'
import './Filter.css'
import './Intro.css'

export class Home extends Component {
    static displayName = Home.name;

    constructor(props) {
        super(props);
        this.state = { value: '', forecasts: [], loading: true };
        this.handleCreateSubmit = this.handleCreateSubmit.bind(this);
        this.handleChange = this.handleChange.bind(this);
        this.handleSubmit = this.handleSubmit.bind(this);
        this.handlePopularClick = this.handlePopularClick.bind(this);
        this.handleLatestClick = this.handleLatestClick.bind(this);
        this.handleRateClick = this.handleRateClick.bind(this);
    }

    componentDidMount() {
        this.populateCourseData();
    }

    async populateCourseData() {
        const response = await fetch('courses');
        const data = await response.json();
        this.setState({ forecasts: data, loading: false });
        console.log(this.state.forecasts);
    }

    handleCreateSubmit() {
        this.props.history.push("/create")
    }

    static renderCoursesCards(courses) {
        return (
            <div className="filter_wrapper">
                <div className="row">
                    {courses.map(course =>
                        <div className="col-sm-4">
                            <div className="card bg-light mb-3" style={{ "maxWidth": "18rem", "minHeight": "350px", "maxHeight": "350px" }}>
                                <div className="card-header">{course.subject} <span style={{ "color": "grey", "fontSize":"12px", "opacity":"0.7" }}>{course.subjectArea}</span></div>
                                <div className="card-body">
                                    <h5 className="card-title"><Link style={{ "color":"#B2EBF2"}} to={`/course/${course.id}`}>{course.name}</Link></h5>
                                    <p className="card-text">{course.description}</p>
                                    <p className="card-text">Subscribers: {course.numberOfSubscribers}</p>
                                    <p className="card-text">Rate: {course.rate}</p>
                                </div>
                            </div>
                        </div>
                    )}
                </div>
            </div>
            )
    }

    handleChange(event) {
        this.setState({ value: event.target.value });
    }

    handleSubmit(event) {
        this.setState({ loading: true });
        this.getFiltered();
        event.preventDefault();
    }

    handlePopularClick() {
        this.setState({ loading: true });
        this.sortBySubscriptions();
    }

    sortBySubscriptions() {
        let coursesSubs = this.state.forecasts;
        coursesSubs.sort(function (a, b) {
            return b.numberOfSubscribers - a.numberOfSubscribers;
        });
        this.setState({ forecasts: coursesSubs, loading: false });

    }

    handleLatestClick() {
        this.setState({ loading: true });
        this.sortByDate();
    }

    sortByDate() {
        let coursesDate = this.state.forecasts;
        coursesDate.sort(function (a, b) {
            return new Date(b.dateCreation) - new Date(a.dateCreation);
        });
        this.setState({ forecasts: coursesDate, loading: false });
    }

    handleRateClick() {
        this.setState({ loading: true });
        this.sortByRate()
    }

    sortByRate() {
        let coursesRate = this.state.forecasts;
        coursesRate.sort(function (a, b) {
            return b.rate - a.rate;
        })
        this.setState({ forecasts: coursesRate, loading: false });
    }

    async getFiltered() {
        if (this.state.value) {
            const response = await fetch(`courses?subject=${this.state.value}`);
            if (response.status != 200) {
               
                const data = await response.json();
                    alert(data.message)
                
            } else {
                const data = await response.json();
                console.log(data);
                this.setState({ forecasts: data, loading: false });
            }
        }
        else {
            this.populateCourseData();
        }
    }

    render() {
        let contents = this.state.loading
            ? <p style={{"textAlign": "center"}}><em>Loading...</em></p>
            : Home.renderCoursesCards(this.state.forecasts);

        return (
            <div>
                <div className="Intro_inner">
                    <h3 style={{
                        "color": "white", "textAlign": "center" }}>
                        Hello! Welcome to GUIDE! <br/>
                        This service allows you to create courses and subscribe courses another users!<br />
                        You can comment courses and their steps.<br />
                        We wish this service will help you to find what you are searched!<br />
                        We hope you will like GUIDE and tell about it your friends<br />
                    </h3>
                    <h4 style={{
                        "color": "white", "textAlign": "center"
                    }}>Create your course?</h4>
                    <form onSubmit={this.handleCreateSubmit}>
                        <input type="submit" className="filter_button btn_center" value="I want to create my course!" />
                    </form>
                </div>

                <div>
                    <div className="filter_wrapper">
                        <button className="btn_flt_nav" onClick={this.handleLatestClick} > Latest</button>
                        <button className="btn_flt_nav" onClick={this.handlePopularClick} > Popular</button>
                        <button className="btn_flt_nav" onClick={this.handleRateClick} > Most liked</button>
                        
                        <input type="text" className="subject_input" value={this.state.value} onChange={this.handleChange} />
                        <button className="filter_button" onClick={this.handleSubmit} > Find</button>

                    </div >
                </div>

                {contents}
            </div>
        );
    }
}
