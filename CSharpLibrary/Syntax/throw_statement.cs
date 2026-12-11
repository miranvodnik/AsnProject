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
	// class associated with syntax rule throw-statement
	//

	[DataContract]
	public class	throw_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule throw-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule throw-statement
		{
			g_throw_statement_1 = 1,	// throw expression-optional ';'

		};
		#endregion
		#region production markers associated with the syntax rule throw-statement

		// markers associated with production: throw-statement -> throw expression-optional ';'

		public enum production_marker_1 : ushort
		{
			m_expression_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule throw-statement

		// Constructor declaration(s) associated with production(s) of syntax rule throw-statement

		//
		// Constructor associated with the following production(s)
		// throw-statement -> throw expression-optional ';'

		//

		public throw_statement (SyntaxTreeToken p_token, expression_optional p_expression_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._throw_statement_ID, (uint) production_kind.g_throw_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_throw = p_token;
			children[1] = m_expression_optional = p_expression_optional;
			children[2] = m_semicolon = p_token_1;
		}

		public throw_statement () { }

		// Copy constructor

		public throw_statement (throw_statement p_throw_statement) : base (p_throw_statement.id, p_throw_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_throw_statement.appInfo;
			switch ((production_kind) p_throw_statement.kind)
			{
				case production_kind.g_throw_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_throw = (p_throw_statement.m_throw != null) ? new SyntaxTreeToken (p_throw_statement.m_throw) : null) != null) m_throw.parent = this;
					if ((children [1] = m_expression_optional = (p_throw_statement.m_expression_optional != null) ? new expression_optional (p_throw_statement.m_expression_optional) : null) != null) m_expression_optional.parent = this;
					if ((children [2] = m_semicolon = (p_throw_statement.m_semicolon != null) ? new SyntaxTreeToken (p_throw_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "throw_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new throw_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_throw?.Dispose ();
			m_expression_optional?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule throw-statement

		// Content changing function(s) associated with production(s) of syntax rule throw-statement

		//
		// Content changing function associated with following production(s)
		// throw-statement -> throw expression-optional ';'

		//

		public void change(SyntaxTreeToken p_token, expression_optional p_expression_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_throw_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_throw = p_token;
			children [1] = m_expression_optional = p_expression_optional;
			children [2] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule throw-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_throw != null) && m_throw.checkInclusion (element) ||
				(m_expression_optional != null) && m_expression_optional.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule throw-statement

		//
		// emit production tree node associated with any production of syntax rule throw-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_throw_statement_1:
					// emit syntax tree node associated with production
					// throw-statement: throw expression-optional ';'

					s += m_throw.Emit (depth - 1);
					s += " ";
					s += m_expression_optional.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule throw-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "throw_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_throw_statement_1:
					// emit syntax tree node associated with production
					// throw-statement: throw expression-optional ';'

					s += "throw";
					s += ' ';
					s += m_expression_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule throw-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule throw-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			throw_statement.production_kind kind = (throw_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case throw_statement.production_kind.g_throw_statement_1:
					// traverse syntax tree node associated with production
					// throw-statement: throw expression-optional ';'

						m_throw.Visit (visitor, appData);
						m_expression_optional.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_throw?.reparent (this);
			m_expression_optional?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule throw-statement
		//

		public void _init ()
		{
			m_throw = null;
			m_expression_optional = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule throw-statement

		// counter of all nodes associated with syntax rule throw-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule throw-statement
		[DataMember (Name = "m_throw")] public SyntaxTreeToken m_throw { get; private set; }
		[DataMember (Name = "m_expression_optional")] public expression_optional m_expression_optional { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule throw-statement

		// delegate function (callback) prototype associated with syntax rule throw-statement
		public delegate bool throw_statement_Callback (SyntaxTreeCallbackReason reason, throw_statement.production_kind kind, throw_statement p_throw_statement);

		// event associated with syntax rule throw-statement
		public event throw_statement_Callback throw_statement_Event;

		// event trigger associated with syntax rule throw-statement
		public bool Raise_throw_statement_Event (SyntaxTreeCallbackReason reason, throw_statement.production_kind kind, throw_statement p_throw_statement)
		{
			bool? status = throw_statement_Event?.Invoke (reason, kind, p_throw_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule throw-statement
		//
		// traverse syntax tree node associated with any production of syntax rule throw-statement
		//

		public void Traverse (throw_statement p_throw_statement)
		{
			if (p_throw_statement.isLocked())
				return;
			p_throw_statement.dolock();
			throw_statement.production_kind kind = (throw_statement.production_kind) p_throw_statement.kind;
			p_throw_statement.turn_reset ();
			if (Raise_throw_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_throw_statement))
			switch (kind)
			{
				case throw_statement.production_kind.g_throw_statement_1:
					// traverse syntax tree node associated with production
					// throw-statement: throw expression-optional ';'

					if (Raise_throw_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_throw_statement))
						Traverse (p_throw_statement.m_expression_optional);
					p_throw_statement.turn_inc ();
					Raise_throw_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_throw_statement);
				break;
			}
			Raise_throw_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_throw_statement);
			p_throw_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule throw-statement
		//

		public void TraverseCommon (throw_statement p_throw_statement)
		{
			throw_statement.production_kind kind = (throw_statement.production_kind) p_throw_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_throw_statement))
			switch (kind)
			{
				case throw_statement.production_kind.g_throw_statement_1:
					// traverse syntax tree node associated with production
					// throw-statement: throw expression-optional ';'

						TraverseCommon (p_throw_statement.m_throw);
						TraverseCommon (p_throw_statement.m_expression_optional);
						TraverseCommon (p_throw_statement.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_throw_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule throw-statement

		//
		// create syntax tree node associated with production
		// throw-statement: throw expression-optional ';'

		//

		public throw_statement throw_statement_1 (SyntaxTreeToken p_token, expression_optional p_expression_optional, SyntaxTreeToken p_token_1)
		{
			throw_statement p_throw_statement_ref = new throw_statement(p_token, p_expression_optional, p_token_1);
			p_token.parent = p_throw_statement_ref;
			p_expression_optional.parent = p_throw_statement_ref;
			p_token_1.parent = p_throw_statement_ref;
			Raise_throw_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, throw_statement.production_kind.g_throw_statement_1, p_throw_statement_ref);
			return p_throw_statement_ref;
		}
		#endregion
	};
}
