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
	// class associated with syntax rule join-into-clause
	//

	[DataContract]
	public class	join_into_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule join-into-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule join-into-clause
		{
			g_join_into_clause_1 = 1,	// join type-optional identifier in expression on expression equals expression into identifier

		};
		#endregion
		#region production markers associated with the syntax rule join-into-clause

		// markers associated with production: join-into-clause -> join type-optional identifier in expression on expression equals expression into identifier

		public enum production_marker_1 : ushort
		{
			m_type_optional,
			m_identifier,
			m_expression,
			m_expression_1,
			m_expression_2,
			m_identifier_1,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule join-into-clause

		// Constructor declaration(s) associated with production(s) of syntax rule join-into-clause

		//
		// Constructor associated with the following production(s)
		// join-into-clause -> join type-optional identifier in expression on expression equals expression into identifier

		//

		public join_into_clause (SyntaxTreeToken p_token, type_optional p_type_optional, identifier p_identifier, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2, expression p_expression_1, SyntaxTreeToken p_token_3, expression p_expression_2, SyntaxTreeToken p_token_4, identifier p_identifier_1) : base ((uint) ProductionID._join_into_clause_ID, (uint) production_kind.g_join_into_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 11);
			children[0] = m_join = p_token;
			children[1] = m_type_optional = p_type_optional;
			children[2] = m_identifier = p_identifier;
			children[3] = m_in = p_token_1;
			children[4] = m_expression = p_expression;
			children[5] = m_on = p_token_2;
			children[6] = m_expression_1 = p_expression_1;
			children[7] = m_equals = p_token_3;
			children[8] = m_expression_2 = p_expression_2;
			children[9] = m_into = p_token_4;
			children[10] = m_identifier_1 = p_identifier_1;
		}

		public join_into_clause () { }

		// Copy constructor

		public join_into_clause (join_into_clause p_join_into_clause) : base (p_join_into_clause.id, p_join_into_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_join_into_clause.appInfo;
			switch ((production_kind) p_join_into_clause.kind)
			{
				case production_kind.g_join_into_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 11);
					if ((children [0] = m_join = (p_join_into_clause.m_join != null) ? new SyntaxTreeToken (p_join_into_clause.m_join) : null) != null) m_join.parent = this;
					if ((children [1] = m_type_optional = (p_join_into_clause.m_type_optional != null) ? new type_optional (p_join_into_clause.m_type_optional) : null) != null) m_type_optional.parent = this;
					if ((children [2] = m_identifier = (p_join_into_clause.m_identifier != null) ? new identifier (p_join_into_clause.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [3] = m_in = (p_join_into_clause.m_in != null) ? new SyntaxTreeToken (p_join_into_clause.m_in) : null) != null) m_in.parent = this;
					if ((children [4] = m_expression = (p_join_into_clause.m_expression != null) ? new expression (p_join_into_clause.m_expression) : null) != null) m_expression.parent = this;
					if ((children [5] = m_on = (p_join_into_clause.m_on != null) ? new SyntaxTreeToken (p_join_into_clause.m_on) : null) != null) m_on.parent = this;
					if ((children [6] = m_expression_1 = (p_join_into_clause.m_expression_1 != null) ? new expression (p_join_into_clause.m_expression_1) : null) != null) m_expression_1.parent = this;
					if ((children [7] = m_equals = (p_join_into_clause.m_equals != null) ? new SyntaxTreeToken (p_join_into_clause.m_equals) : null) != null) m_equals.parent = this;
					if ((children [8] = m_expression_2 = (p_join_into_clause.m_expression_2 != null) ? new expression (p_join_into_clause.m_expression_2) : null) != null) m_expression_2.parent = this;
					if ((children [9] = m_into = (p_join_into_clause.m_into != null) ? new SyntaxTreeToken (p_join_into_clause.m_into) : null) != null) m_into.parent = this;
					if ((children [10] = m_identifier_1 = (p_join_into_clause.m_identifier_1 != null) ? new identifier (p_join_into_clause.m_identifier_1) : null) != null) m_identifier_1.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "join_into_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new join_into_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_join?.Dispose ();
			m_type_optional?.Dispose ();
			m_identifier?.Dispose ();
			m_identifier_1?.Dispose ();
			m_in?.Dispose ();
			m_expression?.Dispose ();
			m_expression_1?.Dispose ();
			m_expression_2?.Dispose ();
			m_on?.Dispose ();
			m_equals?.Dispose ();
			m_into?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule join-into-clause

		// Content changing function(s) associated with production(s) of syntax rule join-into-clause

		//
		// Content changing function associated with following production(s)
		// join-into-clause -> join type-optional identifier in expression on expression equals expression into identifier

		//

		public void change(SyntaxTreeToken p_token, type_optional p_type_optional, identifier p_identifier, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2, expression p_expression_1, SyntaxTreeToken p_token_3, expression p_expression_2, SyntaxTreeToken p_token_4, identifier p_identifier_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_join_into_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 11);
			children [0] = m_join = p_token;
			children [1] = m_type_optional = p_type_optional;
			children [2] = m_identifier = p_identifier;
			children [3] = m_in = p_token_1;
			children [4] = m_expression = p_expression;
			children [5] = m_on = p_token_2;
			children [6] = m_expression_1 = p_expression_1;
			children [7] = m_equals = p_token_3;
			children [8] = m_expression_2 = p_expression_2;
			children [9] = m_into = p_token_4;
			children [10] = m_identifier_1 = p_identifier_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule join-into-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_join != null) && m_join.checkInclusion (element) ||
				(m_type_optional != null) && m_type_optional.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_identifier_1 != null) && m_identifier_1.checkInclusion (element) ||
				(m_in != null) && m_in.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_expression_1 != null) && m_expression_1.checkInclusion (element) ||
				(m_expression_2 != null) && m_expression_2.checkInclusion (element) ||
				(m_on != null) && m_on.checkInclusion (element) ||
				(m_equals != null) && m_equals.checkInclusion (element) ||
				(m_into != null) && m_into.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule join-into-clause

		//
		// emit production tree node associated with any production of syntax rule join-into-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_join_into_clause_1:
					// emit syntax tree node associated with production
					// join-into-clause: join type-optional identifier in expression on expression equals expression into identifier

					s += m_join.Emit (depth - 1);
					s += " ";
					s += m_type_optional.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_in.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_on.Emit (depth - 1);
					s += " ";
					s += m_expression_1.Emit (depth - 1);
					s += " ";
					s += m_equals.Emit (depth - 1);
					s += " ";
					s += m_expression_2.Emit (depth - 1);
					s += " ";
					s += m_into.Emit (depth - 1);
					s += " ";
					s += m_identifier_1.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule join-into-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "join_into_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_join_into_clause_1:
					// emit syntax tree node associated with production
					// join-into-clause: join type-optional identifier in expression on expression equals expression into identifier

					s += "join";
					s += ' ';
					s += m_type_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "in";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "on";
					s += ' ';
					s += m_expression_1.EmitProductionTree (depth - 1);
					s += ' ';
					s += "equals";
					s += ' ';
					s += m_expression_2.EmitProductionTree (depth - 1);
					s += ' ';
					s += "into";
					s += ' ';
					s += m_identifier_1.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule join-into-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule join-into-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			join_into_clause.production_kind kind = (join_into_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case join_into_clause.production_kind.g_join_into_clause_1:
					// traverse syntax tree node associated with production
					// join-into-clause: join type-optional identifier in expression on expression equals expression into identifier

						m_join.Visit (visitor, appData);
						m_type_optional.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_in.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_on.Visit (visitor, appData);
						m_expression_1.Visit (visitor, appData);
						m_equals.Visit (visitor, appData);
						m_expression_2.Visit (visitor, appData);
						m_into.Visit (visitor, appData);
						m_identifier_1.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_join?.reparent (this);
			m_type_optional?.reparent (this);
			m_identifier?.reparent (this);
			m_identifier_1?.reparent (this);

			m_in?.reparent (this);
			m_expression?.reparent (this);
			m_expression_1?.reparent (this);

			m_expression_2?.reparent (this);

			m_on?.reparent (this);
			m_equals?.reparent (this);
			m_into?.reparent (this);
		}

		//
		// initialize object associated with syntax rule join-into-clause
		//

		public void _init ()
		{
			m_join = null;
			m_type_optional = null;
			m_identifier = null;
			m_identifier_1 = null;
			m_in = null;
			m_expression = null;
			m_expression_1 = null;
			m_expression_2 = null;
			m_on = null;
			m_equals = null;
			m_into = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule join-into-clause

		// counter of all nodes associated with syntax rule join-into-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule join-into-clause
		[DataMember (Name = "m_join")] public SyntaxTreeToken m_join { get; private set; }
		[DataMember (Name = "m_type_optional")] public type_optional m_type_optional { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_identifier_1")] public identifier m_identifier_1 { get; private set; }
		[DataMember (Name = "m_in")] public SyntaxTreeToken m_in { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_expression_1")] public expression m_expression_1 { get; private set; }
		[DataMember (Name = "m_expression_2")] public expression m_expression_2 { get; private set; }
		[DataMember (Name = "m_on")] public SyntaxTreeToken m_on { get; private set; }
		[DataMember (Name = "m_equals")] public SyntaxTreeToken m_equals { get; private set; }
		[DataMember (Name = "m_into")] public SyntaxTreeToken m_into { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule join-into-clause

		// delegate function (callback) prototype associated with syntax rule join-into-clause
		public delegate bool join_into_clause_Callback (SyntaxTreeCallbackReason reason, join_into_clause.production_kind kind, join_into_clause p_join_into_clause);

		// event associated with syntax rule join-into-clause
		public event join_into_clause_Callback join_into_clause_Event;

		// event trigger associated with syntax rule join-into-clause
		public bool Raise_join_into_clause_Event (SyntaxTreeCallbackReason reason, join_into_clause.production_kind kind, join_into_clause p_join_into_clause)
		{
			bool? status = join_into_clause_Event?.Invoke (reason, kind, p_join_into_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule join-into-clause
		//
		// traverse syntax tree node associated with any production of syntax rule join-into-clause
		//

		public void Traverse (join_into_clause p_join_into_clause)
		{
			if (p_join_into_clause.isLocked())
				return;
			p_join_into_clause.dolock();
			join_into_clause.production_kind kind = (join_into_clause.production_kind) p_join_into_clause.kind;
			p_join_into_clause.turn_reset ();
			if (Raise_join_into_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_join_into_clause))
			switch (kind)
			{
				case join_into_clause.production_kind.g_join_into_clause_1:
					// traverse syntax tree node associated with production
					// join-into-clause: join type-optional identifier in expression on expression equals expression into identifier

					if (Raise_join_into_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_join_into_clause))
						Traverse (p_join_into_clause.m_type_optional);
					p_join_into_clause.turn_inc ();
					if (Raise_join_into_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_join_into_clause))
						Traverse (p_join_into_clause.m_identifier);
					p_join_into_clause.turn_inc ();
					if (Raise_join_into_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_join_into_clause))
						Traverse (p_join_into_clause.m_expression);
					p_join_into_clause.turn_inc ();
					if (Raise_join_into_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_join_into_clause))
						Traverse (p_join_into_clause.m_expression_1);
					p_join_into_clause.turn_inc ();
					if (Raise_join_into_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_join_into_clause))
						Traverse (p_join_into_clause.m_expression_2);
					p_join_into_clause.turn_inc ();
					if (Raise_join_into_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_join_into_clause))
						Traverse (p_join_into_clause.m_identifier_1);
					p_join_into_clause.turn_inc ();
					Raise_join_into_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_join_into_clause);
				break;
			}
			Raise_join_into_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_join_into_clause);
			p_join_into_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule join-into-clause
		//

		public void TraverseCommon (join_into_clause p_join_into_clause)
		{
			join_into_clause.production_kind kind = (join_into_clause.production_kind) p_join_into_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_join_into_clause))
			switch (kind)
			{
				case join_into_clause.production_kind.g_join_into_clause_1:
					// traverse syntax tree node associated with production
					// join-into-clause: join type-optional identifier in expression on expression equals expression into identifier

						TraverseCommon (p_join_into_clause.m_join);
						TraverseCommon (p_join_into_clause.m_type_optional);
						TraverseCommon (p_join_into_clause.m_identifier);
						TraverseCommon (p_join_into_clause.m_in);
						TraverseCommon (p_join_into_clause.m_expression);
						TraverseCommon (p_join_into_clause.m_on);
						TraverseCommon (p_join_into_clause.m_expression_1);
						TraverseCommon (p_join_into_clause.m_equals);
						TraverseCommon (p_join_into_clause.m_expression_2);
						TraverseCommon (p_join_into_clause.m_into);
						TraverseCommon (p_join_into_clause.m_identifier_1);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_join_into_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule join-into-clause

		//
		// create syntax tree node associated with production
		// join-into-clause: join type-optional identifier in expression on expression equals expression into identifier

		//

		public join_into_clause join_into_clause_1 (SyntaxTreeToken p_token, type_optional p_type_optional, identifier p_identifier, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2, expression p_expression_1, SyntaxTreeToken p_token_3, expression p_expression_2, SyntaxTreeToken p_token_4, identifier p_identifier_1)
		{
			join_into_clause p_join_into_clause_ref = new join_into_clause(p_token, p_type_optional, p_identifier, p_token_1, p_expression, p_token_2, p_expression_1, p_token_3, p_expression_2, p_token_4, p_identifier_1);
			p_token.parent = p_join_into_clause_ref;
			p_type_optional.parent = p_join_into_clause_ref;
			p_identifier.parent = p_join_into_clause_ref;
			p_token_1.parent = p_join_into_clause_ref;
			p_expression.parent = p_join_into_clause_ref;
			p_token_2.parent = p_join_into_clause_ref;
			p_expression_1.parent = p_join_into_clause_ref;
			p_token_3.parent = p_join_into_clause_ref;
			p_expression_2.parent = p_join_into_clause_ref;
			p_token_4.parent = p_join_into_clause_ref;
			p_identifier_1.parent = p_join_into_clause_ref;
			Raise_join_into_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, join_into_clause.production_kind.g_join_into_clause_1, p_join_into_clause_ref);
			return p_join_into_clause_ref;
		}
		#endregion
	};
}
