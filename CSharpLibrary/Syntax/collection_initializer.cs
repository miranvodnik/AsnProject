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
	// class associated with syntax rule collection-initializer
	//

	[DataContract]
	public class	collection_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule collection-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule collection-initializer
		{
			g_collection_initializer_1 = 1,	// '{' element-initializer-list-optional coma-sign-optional '}'

		};
		#endregion
		#region production markers associated with the syntax rule collection-initializer

		// markers associated with production: collection-initializer -> '{' element-initializer-list-optional coma-sign-optional '}'

		public enum production_marker_1 : ushort
		{
			m_element_initializer_list_optional,
			m_coma_sign_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule collection-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule collection-initializer

		//
		// Constructor associated with the following production(s)
		// collection-initializer -> '{' element-initializer-list-optional coma-sign-optional '}'

		//

		public collection_initializer (SyntaxTreeToken p_token, element_initializer_list_optional p_element_initializer_list_optional, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._collection_initializer_ID, (uint) production_kind.g_collection_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_lcb = p_token;
			children[1] = m_element_initializer_list_optional = p_element_initializer_list_optional;
			children[2] = m_coma_sign_optional = p_coma_sign_optional;
			children[3] = m_rcb = p_token_1;
		}

		public collection_initializer () { }

		// Copy constructor

		public collection_initializer (collection_initializer p_collection_initializer) : base (p_collection_initializer.id, p_collection_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_collection_initializer.appInfo;
			switch ((production_kind) p_collection_initializer.kind)
			{
				case production_kind.g_collection_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_lcb = (p_collection_initializer.m_lcb != null) ? new SyntaxTreeToken (p_collection_initializer.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_element_initializer_list_optional = (p_collection_initializer.m_element_initializer_list_optional != null) ? new element_initializer_list_optional (p_collection_initializer.m_element_initializer_list_optional) : null) != null) m_element_initializer_list_optional.parent = this;
					if ((children [2] = m_coma_sign_optional = (p_collection_initializer.m_coma_sign_optional != null) ? new coma_sign_optional (p_collection_initializer.m_coma_sign_optional) : null) != null) m_coma_sign_optional.parent = this;
					if ((children [3] = m_rcb = (p_collection_initializer.m_rcb != null) ? new SyntaxTreeToken (p_collection_initializer.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "collection_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new collection_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lcb?.Dispose ();
			m_element_initializer_list_optional?.Dispose ();
			m_coma_sign_optional?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule collection-initializer

		// Content changing function(s) associated with production(s) of syntax rule collection-initializer

		//
		// Content changing function associated with following production(s)
		// collection-initializer -> '{' element-initializer-list-optional coma-sign-optional '}'

		//

		public void change(SyntaxTreeToken p_token, element_initializer_list_optional p_element_initializer_list_optional, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_collection_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_lcb = p_token;
			children [1] = m_element_initializer_list_optional = p_element_initializer_list_optional;
			children [2] = m_coma_sign_optional = p_coma_sign_optional;
			children [3] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule collection-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_element_initializer_list_optional != null) && m_element_initializer_list_optional.checkInclusion (element) ||
				(m_coma_sign_optional != null) && m_coma_sign_optional.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule collection-initializer

		//
		// emit production tree node associated with any production of syntax rule collection-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_collection_initializer_1:
					// emit syntax tree node associated with production
					// collection-initializer: '{' element-initializer-list-optional coma-sign-optional '}'

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_element_initializer_list_optional.Emit (depth - 1);
					s += " ";
					s += m_coma_sign_optional.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule collection-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "collection_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_collection_initializer_1:
					// emit syntax tree node associated with production
					// collection-initializer: '{' element-initializer-list-optional coma-sign-optional '}'

					s += "lcb";
					s += ' ';
					s += m_element_initializer_list_optional.EmitProductionTree (depth - 1);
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
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule collection-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule collection-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			collection_initializer.production_kind kind = (collection_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case collection_initializer.production_kind.g_collection_initializer_1:
					// traverse syntax tree node associated with production
					// collection-initializer: '{' element-initializer-list-optional coma-sign-optional '}'

						m_lcb.Visit (visitor, appData);
						m_element_initializer_list_optional.Visit (visitor, appData);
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
			m_element_initializer_list_optional?.reparent (this);
			m_coma_sign_optional?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule collection-initializer
		//

		public void _init ()
		{
			m_lcb = null;
			m_element_initializer_list_optional = null;
			m_coma_sign_optional = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule collection-initializer

		// counter of all nodes associated with syntax rule collection-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule collection-initializer
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_element_initializer_list_optional")] public element_initializer_list_optional m_element_initializer_list_optional { get; private set; }
		[DataMember (Name = "m_coma_sign_optional")] public coma_sign_optional m_coma_sign_optional { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule collection-initializer

		// delegate function (callback) prototype associated with syntax rule collection-initializer
		public delegate bool collection_initializer_Callback (SyntaxTreeCallbackReason reason, collection_initializer.production_kind kind, collection_initializer p_collection_initializer);

		// event associated with syntax rule collection-initializer
		public event collection_initializer_Callback collection_initializer_Event;

		// event trigger associated with syntax rule collection-initializer
		public bool Raise_collection_initializer_Event (SyntaxTreeCallbackReason reason, collection_initializer.production_kind kind, collection_initializer p_collection_initializer)
		{
			bool? status = collection_initializer_Event?.Invoke (reason, kind, p_collection_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule collection-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule collection-initializer
		//

		public void Traverse (collection_initializer p_collection_initializer)
		{
			if (p_collection_initializer.isLocked())
				return;
			p_collection_initializer.dolock();
			collection_initializer.production_kind kind = (collection_initializer.production_kind) p_collection_initializer.kind;
			p_collection_initializer.turn_reset ();
			if (Raise_collection_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_collection_initializer))
			switch (kind)
			{
				case collection_initializer.production_kind.g_collection_initializer_1:
					// traverse syntax tree node associated with production
					// collection-initializer: '{' element-initializer-list-optional coma-sign-optional '}'

					if (Raise_collection_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_collection_initializer))
						Traverse (p_collection_initializer.m_element_initializer_list_optional);
					p_collection_initializer.turn_inc ();
					if (Raise_collection_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_collection_initializer))
						Traverse (p_collection_initializer.m_coma_sign_optional);
					p_collection_initializer.turn_inc ();
					Raise_collection_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_collection_initializer);
				break;
			}
			Raise_collection_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_collection_initializer);
			p_collection_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule collection-initializer
		//

		public void TraverseCommon (collection_initializer p_collection_initializer)
		{
			collection_initializer.production_kind kind = (collection_initializer.production_kind) p_collection_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_collection_initializer))
			switch (kind)
			{
				case collection_initializer.production_kind.g_collection_initializer_1:
					// traverse syntax tree node associated with production
					// collection-initializer: '{' element-initializer-list-optional coma-sign-optional '}'

						TraverseCommon (p_collection_initializer.m_lcb);
						TraverseCommon (p_collection_initializer.m_element_initializer_list_optional);
						TraverseCommon (p_collection_initializer.m_coma_sign_optional);
						TraverseCommon (p_collection_initializer.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_collection_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule collection-initializer

		//
		// create syntax tree node associated with production
		// collection-initializer: '{' element-initializer-list-optional coma-sign-optional '}'

		//

		public collection_initializer collection_initializer_1 (SyntaxTreeToken p_token, element_initializer_list_optional p_element_initializer_list_optional, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1)
		{
			collection_initializer p_collection_initializer_ref = new collection_initializer(p_token, p_element_initializer_list_optional, p_coma_sign_optional, p_token_1);
			p_token.parent = p_collection_initializer_ref;
			p_element_initializer_list_optional.parent = p_collection_initializer_ref;
			p_coma_sign_optional.parent = p_collection_initializer_ref;
			p_token_1.parent = p_collection_initializer_ref;
			Raise_collection_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, collection_initializer.production_kind.g_collection_initializer_1, p_collection_initializer_ref);
			return p_collection_initializer_ref;
		}
		#endregion
	};
}
