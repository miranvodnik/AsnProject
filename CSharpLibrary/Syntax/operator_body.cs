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
	// class associated with syntax rule operator-body
	//

	[DataContract]
	public class	operator_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule operator-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule operator-body
		{
			g_operator_body_1 = 1,	// block

			g_operator_body_2 = 2,	// '=>' expression ';'

			g_operator_body_3 = 3,	// ';'

		};
		#endregion
		#region production markers associated with the syntax rule operator-body

		// markers associated with production: operator-body -> block

		public enum production_marker_1 : ushort
		{
			m_block,
			final
		};

		// markers associated with production: operator-body -> '=>' expression ';'

		public enum production_marker_2 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: operator-body -> ';'

		public enum production_marker_3 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule operator-body

		// Constructor declaration(s) associated with production(s) of syntax rule operator-body

		//
		// Constructor associated with the following production(s)
		// operator-body -> block

		//

		public operator_body (block p_block) : base ((uint) ProductionID._operator_body_ID, (uint) production_kind.g_operator_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_block = p_block;
		}

		//
		// Constructor associated with the following production(s)
		// operator-body -> '=>' expression ';'

		//

		public operator_body (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._operator_body_ID, (uint) production_kind.g_operator_body_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lambda_op = p_token;
			children[1] = m_expression = p_expression;
			children[2] = m_semicolon = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// operator-body -> ';'

		//

		public operator_body (SyntaxTreeToken p_token) : base ((uint) ProductionID._operator_body_ID, (uint) production_kind.g_operator_body_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_semicolon = p_token;
		}

		public operator_body () { }

		// Copy constructor

		public operator_body (operator_body p_operator_body) : base (p_operator_body.id, p_operator_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_operator_body.appInfo;
			switch ((production_kind) p_operator_body.kind)
			{
				case production_kind.g_operator_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_block = (p_operator_body.m_block != null) ? new block (p_operator_body.m_block) : null) != null) m_block.parent = this;
					break;
				case production_kind.g_operator_body_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lambda_op = (p_operator_body.m_lambda_op != null) ? new SyntaxTreeToken (p_operator_body.m_lambda_op) : null) != null) m_lambda_op.parent = this;
					if ((children [1] = m_expression = (p_operator_body.m_expression != null) ? new expression (p_operator_body.m_expression) : null) != null) m_expression.parent = this;
					if ((children [2] = m_semicolon = (p_operator_body.m_semicolon != null) ? new SyntaxTreeToken (p_operator_body.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_operator_body_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_semicolon = (p_operator_body.m_semicolon != null) ? new SyntaxTreeToken (p_operator_body.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "operator_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new operator_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_block?.Dispose ();
			m_lambda_op?.Dispose ();
			m_expression?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule operator-body

		// Content changing function(s) associated with production(s) of syntax rule operator-body

		//
		// Content changing function associated with following production(s)
		// operator-body -> block

		//

		public void change(block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_operator_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_block = p_block;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// operator-body -> '=>' expression ';'

		//

		public void change(SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_operator_body_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lambda_op = p_token;
			children [1] = m_expression = p_expression;
			children [2] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// operator-body -> ';'

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_operator_body_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_semicolon = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule operator-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				(m_lambda_op != null) && m_lambda_op.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule operator-body

		//
		// emit production tree node associated with any production of syntax rule operator-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_operator_body_1:
					// emit syntax tree node associated with production
					// operator-body: block

					s += m_block.Emit (depth - 1);
				break;
				case production_kind.g_operator_body_2:
					// emit syntax tree node associated with production
					// operator-body: '=>' expression ';'

					s += m_lambda_op.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_operator_body_3:
					// emit syntax tree node associated with production
					// operator-body: ';'

					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule operator-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "operator_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_operator_body_1:
					// emit syntax tree node associated with production
					// operator-body: block

					s += m_block.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_operator_body_2:
					// emit syntax tree node associated with production
					// operator-body: '=>' expression ';'

					s += "lambda_op";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_operator_body_3:
					// emit syntax tree node associated with production
					// operator-body: ';'

					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule operator-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule operator-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			operator_body.production_kind kind = (operator_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case operator_body.production_kind.g_operator_body_1:
					// traverse syntax tree node associated with production
					// operator-body: block

						m_block.Visit (visitor, appData);
				break;
				case operator_body.production_kind.g_operator_body_2:
					// traverse syntax tree node associated with production
					// operator-body: '=>' expression ';'

						m_lambda_op.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case operator_body.production_kind.g_operator_body_3:
					// traverse syntax tree node associated with production
					// operator-body: ';'

						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_block?.reparent (this);
			m_lambda_op?.reparent (this);
			m_expression?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule operator-body
		//

		public void _init ()
		{
			m_block = null;
			m_lambda_op = null;
			m_expression = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule operator-body

		// counter of all nodes associated with syntax rule operator-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule operator-body
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		[DataMember (Name = "m_lambda_op")] public SyntaxTreeToken m_lambda_op { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule operator-body

		// delegate function (callback) prototype associated with syntax rule operator-body
		public delegate bool operator_body_Callback (SyntaxTreeCallbackReason reason, operator_body.production_kind kind, operator_body p_operator_body);

		// event associated with syntax rule operator-body
		public event operator_body_Callback operator_body_Event;

		// event trigger associated with syntax rule operator-body
		public bool Raise_operator_body_Event (SyntaxTreeCallbackReason reason, operator_body.production_kind kind, operator_body p_operator_body)
		{
			bool? status = operator_body_Event?.Invoke (reason, kind, p_operator_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule operator-body
		//
		// traverse syntax tree node associated with any production of syntax rule operator-body
		//

		public void Traverse (operator_body p_operator_body)
		{
			if (p_operator_body.isLocked())
				return;
			p_operator_body.dolock();
			operator_body.production_kind kind = (operator_body.production_kind) p_operator_body.kind;
			p_operator_body.turn_reset ();
			if (Raise_operator_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_operator_body))
			switch (kind)
			{
				case operator_body.production_kind.g_operator_body_1:
					// traverse syntax tree node associated with production
					// operator-body: block

					if (Raise_operator_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_body))
						Traverse (p_operator_body.m_block);
					p_operator_body.turn_inc ();
					Raise_operator_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_body);
				break;
				case operator_body.production_kind.g_operator_body_2:
					// traverse syntax tree node associated with production
					// operator-body: '=>' expression ';'

					if (Raise_operator_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_body))
						Traverse (p_operator_body.m_expression);
					p_operator_body.turn_inc ();
					Raise_operator_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_body);
				break;
				case operator_body.production_kind.g_operator_body_3:
					// traverse syntax tree node associated with production
					// operator-body: ';'

				break;
			}
			Raise_operator_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_operator_body);
			p_operator_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule operator-body
		//

		public void TraverseCommon (operator_body p_operator_body)
		{
			operator_body.production_kind kind = (operator_body.production_kind) p_operator_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_operator_body))
			switch (kind)
			{
				case operator_body.production_kind.g_operator_body_1:
					// traverse syntax tree node associated with production
					// operator-body: block

						TraverseCommon (p_operator_body.m_block);
				break;
				case operator_body.production_kind.g_operator_body_2:
					// traverse syntax tree node associated with production
					// operator-body: '=>' expression ';'

						TraverseCommon (p_operator_body.m_lambda_op);
						TraverseCommon (p_operator_body.m_expression);
						TraverseCommon (p_operator_body.m_semicolon);
				break;
				case operator_body.production_kind.g_operator_body_3:
					// traverse syntax tree node associated with production
					// operator-body: ';'

						TraverseCommon (p_operator_body.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_operator_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule operator-body

		//
		// create syntax tree node associated with production
		// operator-body: block

		//

		public operator_body operator_body_1 (block p_block)
		{
			operator_body p_operator_body_ref = new operator_body(p_block);
			p_block.parent = p_operator_body_ref;
			Raise_operator_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_body.production_kind.g_operator_body_1, p_operator_body_ref);
			return p_operator_body_ref;
		}

		//
		// create syntax tree node associated with production
		// operator-body: '=>' expression ';'

		//

		public operator_body operator_body_2 (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			operator_body p_operator_body_ref = new operator_body(p_token, p_expression, p_token_1);
			p_token.parent = p_operator_body_ref;
			p_expression.parent = p_operator_body_ref;
			p_token_1.parent = p_operator_body_ref;
			Raise_operator_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_body.production_kind.g_operator_body_2, p_operator_body_ref);
			return p_operator_body_ref;
		}

		//
		// create syntax tree node associated with production
		// operator-body: ';'

		//

		public operator_body operator_body_3 (SyntaxTreeToken p_token)
		{
			operator_body p_operator_body_ref = new operator_body(p_token);
			p_token.parent = p_operator_body_ref;
			Raise_operator_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_body.production_kind.g_operator_body_3, p_operator_body_ref);
			return p_operator_body_ref;
		}
		#endregion
	};
}
