//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule type-parameter-constraints-clause
	//

	[DataContract]
	public class	type_parameter_constraints_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-parameter-constraints-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-parameter-constraints-clause
		{
			g_type_parameter_constraints_clause_1 = 1,	// where type-parameter ':' type-parameter-constraints

		};
		#endregion
		#region production markers associated with the syntax rule type-parameter-constraints-clause

		// markers associated with production: type-parameter-constraints-clause -> where type-parameter ':' type-parameter-constraints

		public enum production_marker_1 : ushort
		{
			m_type_parameter,
			m_type_parameter_constraints,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-parameter-constraints-clause

		// Constructor declaration(s) associated with production(s) of syntax rule type-parameter-constraints-clause

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints-clause -> where type-parameter ':' type-parameter-constraints

		//

		public type_parameter_constraints_clause (SyntaxTreeToken p_token, type_parameter p_type_parameter, SyntaxTreeToken p_token_1, type_parameter_constraints p_type_parameter_constraints) : base ((uint) ProductionID._type_parameter_constraints_clause_ID, (uint) production_kind.g_type_parameter_constraints_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_where = p_token;
			children[1] = m_type_parameter = p_type_parameter;
			children[2] = m_colon = p_token_1;
			children[3] = m_type_parameter_constraints = p_type_parameter_constraints;
		}

		public type_parameter_constraints_clause () { }

		// Copy constructor

		public type_parameter_constraints_clause (type_parameter_constraints_clause p_type_parameter_constraints_clause) : base (p_type_parameter_constraints_clause.id, p_type_parameter_constraints_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_parameter_constraints_clause.appInfo;
			switch ((production_kind) p_type_parameter_constraints_clause.kind)
			{
				case production_kind.g_type_parameter_constraints_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_where = (p_type_parameter_constraints_clause.m_where != null) ? new SyntaxTreeToken (p_type_parameter_constraints_clause.m_where) : null) != null) m_where.parent = this;
					if ((children [1] = m_type_parameter = (p_type_parameter_constraints_clause.m_type_parameter != null) ? new type_parameter (p_type_parameter_constraints_clause.m_type_parameter) : null) != null) m_type_parameter.parent = this;
					if ((children [2] = m_colon = (p_type_parameter_constraints_clause.m_colon != null) ? new SyntaxTreeToken (p_type_parameter_constraints_clause.m_colon) : null) != null) m_colon.parent = this;
					if ((children [3] = m_type_parameter_constraints = (p_type_parameter_constraints_clause.m_type_parameter_constraints != null) ? new type_parameter_constraints (p_type_parameter_constraints_clause.m_type_parameter_constraints) : null) != null) m_type_parameter_constraints.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_parameter_constraints_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_parameter_constraints_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_where?.Dispose ();
			m_type_parameter?.Dispose ();
			m_colon?.Dispose ();
			m_type_parameter_constraints?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-parameter-constraints-clause

		// Content changing function(s) associated with production(s) of syntax rule type-parameter-constraints-clause

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints-clause -> where type-parameter ':' type-parameter-constraints

		//

		public void change(SyntaxTreeToken p_token, type_parameter p_type_parameter, SyntaxTreeToken p_token_1, type_parameter_constraints p_type_parameter_constraints)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_where = p_token;
			children [1] = m_type_parameter = p_type_parameter;
			children [2] = m_colon = p_token_1;
			children [3] = m_type_parameter_constraints = p_type_parameter_constraints;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-parameter-constraints-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_where != null) && m_where.checkInclusion (element) ||
				(m_type_parameter != null) && m_type_parameter.checkInclusion (element) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				(m_type_parameter_constraints != null) && m_type_parameter_constraints.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-parameter-constraints-clause

		//
		// emit production tree node associated with any production of syntax rule type-parameter-constraints-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_type_parameter_constraints_clause_1:
					// emit syntax tree node associated with production
					// type-parameter-constraints-clause: where type-parameter ':' type-parameter-constraints

					s += m_where.Emit (depth - 1);
					s += " ";
					s += m_type_parameter.Emit (depth - 1);
					s += " ";
					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_type_parameter_constraints.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-parameter-constraints-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "type_parameter_constraints_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_type_parameter_constraints_clause_1:
					// emit syntax tree node associated with production
					// type-parameter-constraints-clause: where type-parameter ':' type-parameter-constraints

					s += "where";
					s += ' ';
					s += m_type_parameter.EmitProductionTree (depth - 1);
					s += ' ';
					s += "colon";
					s += ' ';
					s += m_type_parameter_constraints.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-parameter-constraints-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			type_parameter_constraints_clause.production_kind kind = (type_parameter_constraints_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case type_parameter_constraints_clause.production_kind.g_type_parameter_constraints_clause_1:
					// traverse syntax tree node associated with production
					// type-parameter-constraints-clause: where type-parameter ':' type-parameter-constraints

						m_where.Visit (visitor, appData);
						m_type_parameter.Visit (visitor, appData);
						m_colon.Visit (visitor, appData);
						m_type_parameter_constraints.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_where?.reparent (this);
			m_type_parameter?.reparent (this);
			m_colon?.reparent (this);
			m_type_parameter_constraints?.reparent (this);
		}

		//
		// initialize object associated with syntax rule type-parameter-constraints-clause
		//

		public void _init ()
		{
			m_where = null;
			m_type_parameter = null;
			m_colon = null;
			m_type_parameter_constraints = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-parameter-constraints-clause

		// counter of all nodes associated with syntax rule type-parameter-constraints-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-parameter-constraints-clause
		[DataMember (Name = "m_where")] public SyntaxTreeToken m_where { get; private set; }
		[DataMember (Name = "m_type_parameter")] public type_parameter m_type_parameter { get; private set; }
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		[DataMember (Name = "m_type_parameter_constraints")] public type_parameter_constraints m_type_parameter_constraints { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-parameter-constraints-clause

		// delegate function (callback) prototype associated with syntax rule type-parameter-constraints-clause
		public delegate bool type_parameter_constraints_clause_Callback (SyntaxTreeCallbackReason reason, type_parameter_constraints_clause.production_kind kind, type_parameter_constraints_clause p_type_parameter_constraints_clause);

		// event associated with syntax rule type-parameter-constraints-clause
		public event type_parameter_constraints_clause_Callback type_parameter_constraints_clause_Event;

		// event trigger associated with syntax rule type-parameter-constraints-clause
		public bool Raise_type_parameter_constraints_clause_Event (SyntaxTreeCallbackReason reason, type_parameter_constraints_clause.production_kind kind, type_parameter_constraints_clause p_type_parameter_constraints_clause)
		{
			bool? status = type_parameter_constraints_clause_Event?.Invoke (reason, kind, p_type_parameter_constraints_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-parameter-constraints-clause
		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints-clause
		//

		public void Traverse (type_parameter_constraints_clause p_type_parameter_constraints_clause)
		{
			if (p_type_parameter_constraints_clause.isLocked())
				return;
			p_type_parameter_constraints_clause.dolock();
			type_parameter_constraints_clause.production_kind kind = (type_parameter_constraints_clause.production_kind) p_type_parameter_constraints_clause.kind;
			p_type_parameter_constraints_clause.turn_reset ();
			if (Raise_type_parameter_constraints_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_type_parameter_constraints_clause))
			switch (kind)
			{
				case type_parameter_constraints_clause.production_kind.g_type_parameter_constraints_clause_1:
					// traverse syntax tree node associated with production
					// type-parameter-constraints-clause: where type-parameter ':' type-parameter-constraints

					if (Raise_type_parameter_constraints_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints_clause))
						Traverse (p_type_parameter_constraints_clause.m_type_parameter);
					p_type_parameter_constraints_clause.turn_inc ();
					if (Raise_type_parameter_constraints_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints_clause))
						Traverse (p_type_parameter_constraints_clause.m_type_parameter_constraints);
					p_type_parameter_constraints_clause.turn_inc ();
					Raise_type_parameter_constraints_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints_clause);
				break;
			}
			Raise_type_parameter_constraints_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_type_parameter_constraints_clause);
			p_type_parameter_constraints_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints-clause
		//

		public void TraverseCommon (type_parameter_constraints_clause p_type_parameter_constraints_clause)
		{
			type_parameter_constraints_clause.production_kind kind = (type_parameter_constraints_clause.production_kind) p_type_parameter_constraints_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_type_parameter_constraints_clause))
			switch (kind)
			{
				case type_parameter_constraints_clause.production_kind.g_type_parameter_constraints_clause_1:
					// traverse syntax tree node associated with production
					// type-parameter-constraints-clause: where type-parameter ':' type-parameter-constraints

						TraverseCommon (p_type_parameter_constraints_clause.m_where);
						TraverseCommon (p_type_parameter_constraints_clause.m_type_parameter);
						TraverseCommon (p_type_parameter_constraints_clause.m_colon);
						TraverseCommon (p_type_parameter_constraints_clause.m_type_parameter_constraints);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_type_parameter_constraints_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-parameter-constraints-clause

		//
		// create syntax tree node associated with production
		// type-parameter-constraints-clause: where type-parameter ':' type-parameter-constraints

		//

		public type_parameter_constraints_clause type_parameter_constraints_clause_1 (SyntaxTreeToken p_token, type_parameter p_type_parameter, SyntaxTreeToken p_token_1, type_parameter_constraints p_type_parameter_constraints)
		{
			type_parameter_constraints_clause p_type_parameter_constraints_clause_ref = new type_parameter_constraints_clause(p_token, p_type_parameter, p_token_1, p_type_parameter_constraints);
			p_token.parent = p_type_parameter_constraints_clause_ref;
			p_type_parameter.parent = p_type_parameter_constraints_clause_ref;
			p_token_1.parent = p_type_parameter_constraints_clause_ref;
			p_type_parameter_constraints.parent = p_type_parameter_constraints_clause_ref;
			Raise_type_parameter_constraints_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints_clause.production_kind.g_type_parameter_constraints_clause_1, p_type_parameter_constraints_clause_ref);
			return p_type_parameter_constraints_clause_ref;
		}
		#endregion
	};
}
