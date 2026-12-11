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
	// class associated with syntax rule lambda-expression
	//

	[DataContract]
	public class	lambda_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule lambda-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule lambda-expression
		{
			g_lambda_expression_1 = 1,	// async-optional anonymous-function-signature '=>' anonymous-function-body

		};
		#endregion
		#region production markers associated with the syntax rule lambda-expression

		// markers associated with production: lambda-expression -> async-optional anonymous-function-signature '=>' anonymous-function-body

		public enum production_marker_1 : ushort
		{
			m_async_optional,
			m_anonymous_function_signature,
			m_anonymous_function_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule lambda-expression

		// Constructor declaration(s) associated with production(s) of syntax rule lambda-expression

		//
		// Constructor associated with the following production(s)
		// lambda-expression -> async-optional anonymous-function-signature '=>' anonymous-function-body

		//

		public lambda_expression (async_optional p_async_optional, anonymous_function_signature p_anonymous_function_signature, SyntaxTreeToken p_token, anonymous_function_body p_anonymous_function_body) : base ((uint) ProductionID._lambda_expression_ID, (uint) production_kind.g_lambda_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_async_optional = p_async_optional;
			children[1] = m_anonymous_function_signature = p_anonymous_function_signature;
			children[2] = m_lambda_op = p_token;
			children[3] = m_anonymous_function_body = p_anonymous_function_body;
		}

		public lambda_expression () { }

		// Copy constructor

		public lambda_expression (lambda_expression p_lambda_expression) : base (p_lambda_expression.id, p_lambda_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_lambda_expression.appInfo;
			switch ((production_kind) p_lambda_expression.kind)
			{
				case production_kind.g_lambda_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_async_optional = (p_lambda_expression.m_async_optional != null) ? new async_optional (p_lambda_expression.m_async_optional) : null) != null) m_async_optional.parent = this;
					if ((children [1] = m_anonymous_function_signature = (p_lambda_expression.m_anonymous_function_signature != null) ? new anonymous_function_signature (p_lambda_expression.m_anonymous_function_signature) : null) != null) m_anonymous_function_signature.parent = this;
					if ((children [2] = m_lambda_op = (p_lambda_expression.m_lambda_op != null) ? new SyntaxTreeToken (p_lambda_expression.m_lambda_op) : null) != null) m_lambda_op.parent = this;
					if ((children [3] = m_anonymous_function_body = (p_lambda_expression.m_anonymous_function_body != null) ? new anonymous_function_body (p_lambda_expression.m_anonymous_function_body) : null) != null) m_anonymous_function_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "lambda_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new lambda_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_async_optional?.Dispose ();
			m_anonymous_function_signature?.Dispose ();
			m_lambda_op?.Dispose ();
			m_anonymous_function_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule lambda-expression

		// Content changing function(s) associated with production(s) of syntax rule lambda-expression

		//
		// Content changing function associated with following production(s)
		// lambda-expression -> async-optional anonymous-function-signature '=>' anonymous-function-body

		//

		public void change(async_optional p_async_optional, anonymous_function_signature p_anonymous_function_signature, SyntaxTreeToken p_token, anonymous_function_body p_anonymous_function_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_lambda_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_async_optional = p_async_optional;
			children [1] = m_anonymous_function_signature = p_anonymous_function_signature;
			children [2] = m_lambda_op = p_token;
			children [3] = m_anonymous_function_body = p_anonymous_function_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule lambda-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_async_optional != null) && m_async_optional.checkInclusion (element) ||
				(m_anonymous_function_signature != null) && m_anonymous_function_signature.checkInclusion (element) ||
				(m_lambda_op != null) && m_lambda_op.checkInclusion (element) ||
				(m_anonymous_function_body != null) && m_anonymous_function_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule lambda-expression

		//
		// emit production tree node associated with any production of syntax rule lambda-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_lambda_expression_1:
					// emit syntax tree node associated with production
					// lambda-expression: async-optional anonymous-function-signature '=>' anonymous-function-body

					s += m_async_optional.Emit (depth - 1);
					s += " ";
					s += m_anonymous_function_signature.Emit (depth - 1);
					s += " ";
					s += m_lambda_op.Emit (depth - 1);
					s += " ";
					s += m_anonymous_function_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule lambda-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "lambda_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_lambda_expression_1:
					// emit syntax tree node associated with production
					// lambda-expression: async-optional anonymous-function-signature '=>' anonymous-function-body

					s += m_async_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_anonymous_function_signature.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lambda_op";
					s += ' ';
					s += m_anonymous_function_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule lambda-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule lambda-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			lambda_expression.production_kind kind = (lambda_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case lambda_expression.production_kind.g_lambda_expression_1:
					// traverse syntax tree node associated with production
					// lambda-expression: async-optional anonymous-function-signature '=>' anonymous-function-body

						m_async_optional.Visit (visitor, appData);
						m_anonymous_function_signature.Visit (visitor, appData);
						m_lambda_op.Visit (visitor, appData);
						m_anonymous_function_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_async_optional?.reparent (this);
			m_anonymous_function_signature?.reparent (this);
			m_lambda_op?.reparent (this);
			m_anonymous_function_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule lambda-expression
		//

		public void _init ()
		{
			m_async_optional = null;
			m_anonymous_function_signature = null;
			m_lambda_op = null;
			m_anonymous_function_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule lambda-expression

		// counter of all nodes associated with syntax rule lambda-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule lambda-expression
		[DataMember (Name = "m_async_optional")] public async_optional m_async_optional { get; private set; }
		[DataMember (Name = "m_anonymous_function_signature")] public anonymous_function_signature m_anonymous_function_signature { get; private set; }
		[DataMember (Name = "m_lambda_op")] public SyntaxTreeToken m_lambda_op { get; private set; }
		[DataMember (Name = "m_anonymous_function_body")] public anonymous_function_body m_anonymous_function_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule lambda-expression

		// delegate function (callback) prototype associated with syntax rule lambda-expression
		public delegate bool lambda_expression_Callback (SyntaxTreeCallbackReason reason, lambda_expression.production_kind kind, lambda_expression p_lambda_expression);

		// event associated with syntax rule lambda-expression
		public event lambda_expression_Callback lambda_expression_Event;

		// event trigger associated with syntax rule lambda-expression
		public bool Raise_lambda_expression_Event (SyntaxTreeCallbackReason reason, lambda_expression.production_kind kind, lambda_expression p_lambda_expression)
		{
			bool? status = lambda_expression_Event?.Invoke (reason, kind, p_lambda_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule lambda-expression
		//
		// traverse syntax tree node associated with any production of syntax rule lambda-expression
		//

		public void Traverse (lambda_expression p_lambda_expression)
		{
			if (p_lambda_expression.isLocked())
				return;
			p_lambda_expression.dolock();
			lambda_expression.production_kind kind = (lambda_expression.production_kind) p_lambda_expression.kind;
			p_lambda_expression.turn_reset ();
			if (Raise_lambda_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_lambda_expression))
			switch (kind)
			{
				case lambda_expression.production_kind.g_lambda_expression_1:
					// traverse syntax tree node associated with production
					// lambda-expression: async-optional anonymous-function-signature '=>' anonymous-function-body

					if (Raise_lambda_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_lambda_expression))
						Traverse (p_lambda_expression.m_async_optional);
					p_lambda_expression.turn_inc ();
					if (Raise_lambda_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_lambda_expression))
						Traverse (p_lambda_expression.m_anonymous_function_signature);
					p_lambda_expression.turn_inc ();
					if (Raise_lambda_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_lambda_expression))
						Traverse (p_lambda_expression.m_anonymous_function_body);
					p_lambda_expression.turn_inc ();
					Raise_lambda_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_lambda_expression);
				break;
			}
			Raise_lambda_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_lambda_expression);
			p_lambda_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule lambda-expression
		//

		public void TraverseCommon (lambda_expression p_lambda_expression)
		{
			lambda_expression.production_kind kind = (lambda_expression.production_kind) p_lambda_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_lambda_expression))
			switch (kind)
			{
				case lambda_expression.production_kind.g_lambda_expression_1:
					// traverse syntax tree node associated with production
					// lambda-expression: async-optional anonymous-function-signature '=>' anonymous-function-body

						TraverseCommon (p_lambda_expression.m_async_optional);
						TraverseCommon (p_lambda_expression.m_anonymous_function_signature);
						TraverseCommon (p_lambda_expression.m_lambda_op);
						TraverseCommon (p_lambda_expression.m_anonymous_function_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_lambda_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule lambda-expression

		//
		// create syntax tree node associated with production
		// lambda-expression: async-optional anonymous-function-signature '=>' anonymous-function-body

		//

		public lambda_expression lambda_expression_1 (async_optional p_async_optional, anonymous_function_signature p_anonymous_function_signature, SyntaxTreeToken p_token, anonymous_function_body p_anonymous_function_body)
		{
			lambda_expression p_lambda_expression_ref = new lambda_expression(p_async_optional, p_anonymous_function_signature, p_token, p_anonymous_function_body);
			p_async_optional.parent = p_lambda_expression_ref;
			p_anonymous_function_signature.parent = p_lambda_expression_ref;
			p_token.parent = p_lambda_expression_ref;
			p_anonymous_function_body.parent = p_lambda_expression_ref;
			Raise_lambda_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, lambda_expression.production_kind.g_lambda_expression_1, p_lambda_expression_ref);
			return p_lambda_expression_ref;
		}
		#endregion
	};
}
