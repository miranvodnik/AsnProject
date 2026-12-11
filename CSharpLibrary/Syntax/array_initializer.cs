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
	// class associated with syntax rule array-initializer
	//

	[DataContract]
	public class	array_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule array-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule array-initializer
		{
			g_array_initializer_1 = 1,	// '{' variable-initializer-list-optional coma-sign-optional '}'

		};
		#endregion
		#region production markers associated with the syntax rule array-initializer

		// markers associated with production: array-initializer -> '{' variable-initializer-list-optional coma-sign-optional '}'

		public enum production_marker_1 : ushort
		{
			m_variable_initializer_list_optional,
			m_coma_sign_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule array-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule array-initializer

		//
		// Constructor associated with the following production(s)
		// array-initializer -> '{' variable-initializer-list-optional coma-sign-optional '}'

		//

		public array_initializer (SyntaxTreeToken p_token, variable_initializer_list_optional p_variable_initializer_list_optional, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._array_initializer_ID, (uint) production_kind.g_array_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_lcb = p_token;
			children[1] = m_variable_initializer_list_optional = p_variable_initializer_list_optional;
			children[2] = m_coma_sign_optional = p_coma_sign_optional;
			children[3] = m_rcb = p_token_1;
		}

		public array_initializer () { }

		// Copy constructor

		public array_initializer (array_initializer p_array_initializer) : base (p_array_initializer.id, p_array_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_array_initializer.appInfo;
			switch ((production_kind) p_array_initializer.kind)
			{
				case production_kind.g_array_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_lcb = (p_array_initializer.m_lcb != null) ? new SyntaxTreeToken (p_array_initializer.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_variable_initializer_list_optional = (p_array_initializer.m_variable_initializer_list_optional != null) ? new variable_initializer_list_optional (p_array_initializer.m_variable_initializer_list_optional) : null) != null) m_variable_initializer_list_optional.parent = this;
					if ((children [2] = m_coma_sign_optional = (p_array_initializer.m_coma_sign_optional != null) ? new coma_sign_optional (p_array_initializer.m_coma_sign_optional) : null) != null) m_coma_sign_optional.parent = this;
					if ((children [3] = m_rcb = (p_array_initializer.m_rcb != null) ? new SyntaxTreeToken (p_array_initializer.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "array_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new array_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lcb?.Dispose ();
			m_variable_initializer_list_optional?.Dispose ();
			m_coma_sign_optional?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule array-initializer

		// Content changing function(s) associated with production(s) of syntax rule array-initializer

		//
		// Content changing function associated with following production(s)
		// array-initializer -> '{' variable-initializer-list-optional coma-sign-optional '}'

		//

		public void change(SyntaxTreeToken p_token, variable_initializer_list_optional p_variable_initializer_list_optional, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_array_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_lcb = p_token;
			children [1] = m_variable_initializer_list_optional = p_variable_initializer_list_optional;
			children [2] = m_coma_sign_optional = p_coma_sign_optional;
			children [3] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule array-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_variable_initializer_list_optional != null) && m_variable_initializer_list_optional.checkInclusion (element) ||
				(m_coma_sign_optional != null) && m_coma_sign_optional.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule array-initializer

		//
		// emit production tree node associated with any production of syntax rule array-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_array_initializer_1:
					// emit syntax tree node associated with production
					// array-initializer: '{' variable-initializer-list-optional coma-sign-optional '}'

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_variable_initializer_list_optional.Emit (depth - 1);
					s += " ";
					s += m_coma_sign_optional.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule array-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "array_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_array_initializer_1:
					// emit syntax tree node associated with production
					// array-initializer: '{' variable-initializer-list-optional coma-sign-optional '}'

					s += "lcb";
					s += ' ';
					s += m_variable_initializer_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_coma_sign_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule array-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule array-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			array_initializer.production_kind kind = (array_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case array_initializer.production_kind.g_array_initializer_1:
					// traverse syntax tree node associated with production
					// array-initializer: '{' variable-initializer-list-optional coma-sign-optional '}'

						m_lcb.Visit (visitor, appData);
						m_variable_initializer_list_optional.Visit (visitor, appData);
						m_coma_sign_optional.Visit (visitor, appData);
						m_rcb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lcb?.reparent (this);
			m_variable_initializer_list_optional?.reparent (this);
			m_coma_sign_optional?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule array-initializer
		//

		public void _init ()
		{
			m_lcb = null;
			m_variable_initializer_list_optional = null;
			m_coma_sign_optional = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule array-initializer

		// counter of all nodes associated with syntax rule array-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule array-initializer
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_variable_initializer_list_optional")] public variable_initializer_list_optional m_variable_initializer_list_optional { get; private set; }
		[DataMember (Name = "m_coma_sign_optional")] public coma_sign_optional m_coma_sign_optional { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule array-initializer

		// delegate function (callback) prototype associated with syntax rule array-initializer
		public delegate bool array_initializer_Callback (SyntaxTreeCallbackReason reason, array_initializer.production_kind kind, array_initializer p_array_initializer);

		// event associated with syntax rule array-initializer
		public event array_initializer_Callback array_initializer_Event;

		// event trigger associated with syntax rule array-initializer
		public bool Raise_array_initializer_Event (SyntaxTreeCallbackReason reason, array_initializer.production_kind kind, array_initializer p_array_initializer)
		{
			bool? status = array_initializer_Event?.Invoke (reason, kind, p_array_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule array-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule array-initializer
		//

		public void Traverse (array_initializer p_array_initializer)
		{
			if (p_array_initializer.isLocked())
				return;
			p_array_initializer.dolock();
			array_initializer.production_kind kind = (array_initializer.production_kind) p_array_initializer.kind;
			p_array_initializer.turn_reset ();
			if (Raise_array_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_array_initializer))
			switch (kind)
			{
				case array_initializer.production_kind.g_array_initializer_1:
					// traverse syntax tree node associated with production
					// array-initializer: '{' variable-initializer-list-optional coma-sign-optional '}'

					if (Raise_array_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_initializer))
						Traverse (p_array_initializer.m_variable_initializer_list_optional);
					p_array_initializer.turn_inc ();
					if (Raise_array_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_initializer))
						Traverse (p_array_initializer.m_coma_sign_optional);
					p_array_initializer.turn_inc ();
					Raise_array_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_initializer);
				break;
			}
			Raise_array_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_array_initializer);
			p_array_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule array-initializer
		//

		public void TraverseCommon (array_initializer p_array_initializer)
		{
			array_initializer.production_kind kind = (array_initializer.production_kind) p_array_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_array_initializer))
			switch (kind)
			{
				case array_initializer.production_kind.g_array_initializer_1:
					// traverse syntax tree node associated with production
					// array-initializer: '{' variable-initializer-list-optional coma-sign-optional '}'

						TraverseCommon (p_array_initializer.m_lcb);
						TraverseCommon (p_array_initializer.m_variable_initializer_list_optional);
						TraverseCommon (p_array_initializer.m_coma_sign_optional);
						TraverseCommon (p_array_initializer.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_array_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule array-initializer

		//
		// create syntax tree node associated with production
		// array-initializer: '{' variable-initializer-list-optional coma-sign-optional '}'

		//

		public array_initializer array_initializer_1 (SyntaxTreeToken p_token, variable_initializer_list_optional p_variable_initializer_list_optional, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1)
		{
			array_initializer p_array_initializer_ref = new array_initializer(p_token, p_variable_initializer_list_optional, p_coma_sign_optional, p_token_1);
			p_token.parent = p_array_initializer_ref;
			p_variable_initializer_list_optional.parent = p_array_initializer_ref;
			p_coma_sign_optional.parent = p_array_initializer_ref;
			p_token_1.parent = p_array_initializer_ref;
			Raise_array_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, array_initializer.production_kind.g_array_initializer_1, p_array_initializer_ref);
			return p_array_initializer_ref;
		}
		#endregion
	};
}
