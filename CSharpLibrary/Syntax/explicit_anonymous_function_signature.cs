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
	// class associated with syntax rule explicit-anonymous-function-signature
	//

	[DataContract]
	public class	explicit_anonymous_function_signature : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule explicit-anonymous-function-signature
		public enum production_kind : ushort	// enumerated production(s) of syntax rule explicit-anonymous-function-signature
		{
			g_explicit_anonymous_function_signature_1 = 1,	// '(' explicit-anonymous-function-parameter-list-optional ')'

		};
		#endregion
		#region production markers associated with the syntax rule explicit-anonymous-function-signature

		// markers associated with production: explicit-anonymous-function-signature -> '(' explicit-anonymous-function-parameter-list-optional ')'

		public enum production_marker_1 : ushort
		{
			m_explicit_anonymous_function_parameter_list_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule explicit-anonymous-function-signature

		// Constructor declaration(s) associated with production(s) of syntax rule explicit-anonymous-function-signature

		//
		// Constructor associated with the following production(s)
		// explicit-anonymous-function-signature -> '(' explicit-anonymous-function-parameter-list-optional ')'

		//

		public explicit_anonymous_function_signature (SyntaxTreeToken p_token, explicit_anonymous_function_parameter_list_optional p_explicit_anonymous_function_parameter_list_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._explicit_anonymous_function_signature_ID, (uint) production_kind.g_explicit_anonymous_function_signature_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lrb = p_token;
			children[1] = m_explicit_anonymous_function_parameter_list_optional = p_explicit_anonymous_function_parameter_list_optional;
			children[2] = m_rrb = p_token_1;
		}

		public explicit_anonymous_function_signature () { }

		// Copy constructor

		public explicit_anonymous_function_signature (explicit_anonymous_function_signature p_explicit_anonymous_function_signature) : base (p_explicit_anonymous_function_signature.id, p_explicit_anonymous_function_signature.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_explicit_anonymous_function_signature.appInfo;
			switch ((production_kind) p_explicit_anonymous_function_signature.kind)
			{
				case production_kind.g_explicit_anonymous_function_signature_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lrb = (p_explicit_anonymous_function_signature.m_lrb != null) ? new SyntaxTreeToken (p_explicit_anonymous_function_signature.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_explicit_anonymous_function_parameter_list_optional = (p_explicit_anonymous_function_signature.m_explicit_anonymous_function_parameter_list_optional != null) ? new explicit_anonymous_function_parameter_list_optional (p_explicit_anonymous_function_signature.m_explicit_anonymous_function_parameter_list_optional) : null) != null) m_explicit_anonymous_function_parameter_list_optional.parent = this;
					if ((children [2] = m_rrb = (p_explicit_anonymous_function_signature.m_rrb != null) ? new SyntaxTreeToken (p_explicit_anonymous_function_signature.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "explicit_anonymous_function_signature" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new explicit_anonymous_function_signature (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lrb?.Dispose ();
			m_explicit_anonymous_function_parameter_list_optional?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule explicit-anonymous-function-signature

		// Content changing function(s) associated with production(s) of syntax rule explicit-anonymous-function-signature

		//
		// Content changing function associated with following production(s)
		// explicit-anonymous-function-signature -> '(' explicit-anonymous-function-parameter-list-optional ')'

		//

		public void change(SyntaxTreeToken p_token, explicit_anonymous_function_parameter_list_optional p_explicit_anonymous_function_parameter_list_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_explicit_anonymous_function_signature_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lrb = p_token;
			children [1] = m_explicit_anonymous_function_parameter_list_optional = p_explicit_anonymous_function_parameter_list_optional;
			children [2] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule explicit-anonymous-function-signature
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_explicit_anonymous_function_parameter_list_optional != null) && m_explicit_anonymous_function_parameter_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule explicit-anonymous-function-signature

		//
		// emit production tree node associated with any production of syntax rule explicit-anonymous-function-signature
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_explicit_anonymous_function_signature_1:
					// emit syntax tree node associated with production
					// explicit-anonymous-function-signature: '(' explicit-anonymous-function-parameter-list-optional ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_explicit_anonymous_function_parameter_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule explicit-anonymous-function-signature
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "explicit_anonymous_function_signature (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_explicit_anonymous_function_signature_1:
					// emit syntax tree node associated with production
					// explicit-anonymous-function-signature: '(' explicit-anonymous-function-parameter-list-optional ')'

					s += "lrb";
					s += ' ';
					s += m_explicit_anonymous_function_parameter_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule explicit-anonymous-function-signature

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule explicit-anonymous-function-signature with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			explicit_anonymous_function_signature.production_kind kind = (explicit_anonymous_function_signature.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case explicit_anonymous_function_signature.production_kind.g_explicit_anonymous_function_signature_1:
					// traverse syntax tree node associated with production
					// explicit-anonymous-function-signature: '(' explicit-anonymous-function-parameter-list-optional ')'

						m_lrb.Visit (visitor, appData);
						m_explicit_anonymous_function_parameter_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lrb?.reparent (this);
			m_explicit_anonymous_function_parameter_list_optional?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule explicit-anonymous-function-signature
		//

		public void _init ()
		{
			m_lrb = null;
			m_explicit_anonymous_function_parameter_list_optional = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule explicit-anonymous-function-signature

		// counter of all nodes associated with syntax rule explicit-anonymous-function-signature
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule explicit-anonymous-function-signature
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_explicit_anonymous_function_parameter_list_optional")] public explicit_anonymous_function_parameter_list_optional m_explicit_anonymous_function_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule explicit-anonymous-function-signature

		// delegate function (callback) prototype associated with syntax rule explicit-anonymous-function-signature
		public delegate bool explicit_anonymous_function_signature_Callback (SyntaxTreeCallbackReason reason, explicit_anonymous_function_signature.production_kind kind, explicit_anonymous_function_signature p_explicit_anonymous_function_signature);

		// event associated with syntax rule explicit-anonymous-function-signature
		public event explicit_anonymous_function_signature_Callback explicit_anonymous_function_signature_Event;

		// event trigger associated with syntax rule explicit-anonymous-function-signature
		public bool Raise_explicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason reason, explicit_anonymous_function_signature.production_kind kind, explicit_anonymous_function_signature p_explicit_anonymous_function_signature)
		{
			bool? status = explicit_anonymous_function_signature_Event?.Invoke (reason, kind, p_explicit_anonymous_function_signature);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule explicit-anonymous-function-signature
		//
		// traverse syntax tree node associated with any production of syntax rule explicit-anonymous-function-signature
		//

		public void Traverse (explicit_anonymous_function_signature p_explicit_anonymous_function_signature)
		{
			if (p_explicit_anonymous_function_signature.isLocked())
				return;
			p_explicit_anonymous_function_signature.dolock();
			explicit_anonymous_function_signature.production_kind kind = (explicit_anonymous_function_signature.production_kind) p_explicit_anonymous_function_signature.kind;
			p_explicit_anonymous_function_signature.turn_reset ();
			if (Raise_explicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_explicit_anonymous_function_signature))
			switch (kind)
			{
				case explicit_anonymous_function_signature.production_kind.g_explicit_anonymous_function_signature_1:
					// traverse syntax tree node associated with production
					// explicit-anonymous-function-signature: '(' explicit-anonymous-function-parameter-list-optional ')'

					if (Raise_explicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_explicit_anonymous_function_signature))
						Traverse (p_explicit_anonymous_function_signature.m_explicit_anonymous_function_parameter_list_optional);
					p_explicit_anonymous_function_signature.turn_inc ();
					Raise_explicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_explicit_anonymous_function_signature);
				break;
			}
			Raise_explicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_explicit_anonymous_function_signature);
			p_explicit_anonymous_function_signature.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule explicit-anonymous-function-signature
		//

		public void TraverseCommon (explicit_anonymous_function_signature p_explicit_anonymous_function_signature)
		{
			explicit_anonymous_function_signature.production_kind kind = (explicit_anonymous_function_signature.production_kind) p_explicit_anonymous_function_signature.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_explicit_anonymous_function_signature))
			switch (kind)
			{
				case explicit_anonymous_function_signature.production_kind.g_explicit_anonymous_function_signature_1:
					// traverse syntax tree node associated with production
					// explicit-anonymous-function-signature: '(' explicit-anonymous-function-parameter-list-optional ')'

						TraverseCommon (p_explicit_anonymous_function_signature.m_lrb);
						TraverseCommon (p_explicit_anonymous_function_signature.m_explicit_anonymous_function_parameter_list_optional);
						TraverseCommon (p_explicit_anonymous_function_signature.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_explicit_anonymous_function_signature);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule explicit-anonymous-function-signature

		//
		// create syntax tree node associated with production
		// explicit-anonymous-function-signature: '(' explicit-anonymous-function-parameter-list-optional ')'

		//

		public explicit_anonymous_function_signature explicit_anonymous_function_signature_1 (SyntaxTreeToken p_token, explicit_anonymous_function_parameter_list_optional p_explicit_anonymous_function_parameter_list_optional, SyntaxTreeToken p_token_1)
		{
			explicit_anonymous_function_signature p_explicit_anonymous_function_signature_ref = new explicit_anonymous_function_signature(p_token, p_explicit_anonymous_function_parameter_list_optional, p_token_1);
			p_token.parent = p_explicit_anonymous_function_signature_ref;
			p_explicit_anonymous_function_parameter_list_optional.parent = p_explicit_anonymous_function_signature_ref;
			p_token_1.parent = p_explicit_anonymous_function_signature_ref;
			Raise_explicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, explicit_anonymous_function_signature.production_kind.g_explicit_anonymous_function_signature_1, p_explicit_anonymous_function_signature_ref);
			return p_explicit_anonymous_function_signature_ref;
		}
		#endregion
	};
}
