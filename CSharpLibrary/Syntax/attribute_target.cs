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
	// class associated with syntax rule attribute-target
	//

	[DataContract]
	public class	attribute_target : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attribute-target
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attribute-target
		{
			g_attribute_target_1 = 1,	// identifier

			g_attribute_target_2 = 2,	// keyword

		};
		#endregion
		#region production markers associated with the syntax rule attribute-target

		// markers associated with production: attribute-target -> identifier

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};

		// markers associated with production: attribute-target -> keyword

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attribute-target

		// Constructor declaration(s) associated with production(s) of syntax rule attribute-target

		//
		// Constructor associated with the following production(s)
		// attribute-target -> identifier

		//

		public attribute_target (identifier p_identifier) : base ((uint) ProductionID._attribute_target_ID, (uint) production_kind.g_attribute_target_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		//
		// Constructor associated with the following production(s)
		// attribute-target -> keyword

		//

		public attribute_target (SyntaxTreeToken p_token) : base ((uint) ProductionID._attribute_target_ID, (uint) production_kind.g_attribute_target_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_keyword = p_token;
		}

		public attribute_target () { }

		// Copy constructor

		public attribute_target (attribute_target p_attribute_target) : base (p_attribute_target.id, p_attribute_target.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attribute_target.appInfo;
			switch ((production_kind) p_attribute_target.kind)
			{
				case production_kind.g_attribute_target_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_attribute_target.m_identifier != null) ? new identifier (p_attribute_target.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				case production_kind.g_attribute_target_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_keyword = (p_attribute_target.m_keyword != null) ? new SyntaxTreeToken (p_attribute_target.m_keyword) : null) != null) m_keyword.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attribute_target" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attribute_target (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_keyword?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attribute-target

		// Content changing function(s) associated with production(s) of syntax rule attribute-target

		//
		// Content changing function associated with following production(s)
		// attribute-target -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_target_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// attribute-target -> keyword

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_target_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_keyword = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attribute-target
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_keyword != null) && m_keyword.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attribute-target

		//
		// emit production tree node associated with any production of syntax rule attribute-target
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_attribute_target_1:
					// emit syntax tree node associated with production
					// attribute-target: identifier

					s += m_identifier.Emit (depth - 1);
				break;
				case production_kind.g_attribute_target_2:
					// emit syntax tree node associated with production
					// attribute-target: keyword

					s += m_keyword.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attribute-target
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "attribute_target (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_attribute_target_1:
					// emit syntax tree node associated with production
					// attribute-target: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_attribute_target_2:
					// emit syntax tree node associated with production
					// attribute-target: keyword

					s += "keyword";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attribute-target

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-target with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			attribute_target.production_kind kind = (attribute_target.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case attribute_target.production_kind.g_attribute_target_1:
					// traverse syntax tree node associated with production
					// attribute-target: identifier

						m_identifier.Visit (visitor, appData);
				break;
				case attribute_target.production_kind.g_attribute_target_2:
					// traverse syntax tree node associated with production
					// attribute-target: keyword

						m_keyword.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_keyword?.reparent (this);
		}

		//
		// initialize object associated with syntax rule attribute-target
		//

		public void _init ()
		{
			m_identifier = null;
			m_keyword = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attribute-target

		// counter of all nodes associated with syntax rule attribute-target
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attribute-target
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_keyword")] public SyntaxTreeToken m_keyword { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attribute-target

		// delegate function (callback) prototype associated with syntax rule attribute-target
		public delegate bool attribute_target_Callback (SyntaxTreeCallbackReason reason, attribute_target.production_kind kind, attribute_target p_attribute_target);

		// event associated with syntax rule attribute-target
		public event attribute_target_Callback attribute_target_Event;

		// event trigger associated with syntax rule attribute-target
		public bool Raise_attribute_target_Event (SyntaxTreeCallbackReason reason, attribute_target.production_kind kind, attribute_target p_attribute_target)
		{
			bool? status = attribute_target_Event?.Invoke (reason, kind, p_attribute_target);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attribute-target
		//
		// traverse syntax tree node associated with any production of syntax rule attribute-target
		//

		public void Traverse (attribute_target p_attribute_target)
		{
			if (p_attribute_target.isLocked())
				return;
			p_attribute_target.dolock();
			attribute_target.production_kind kind = (attribute_target.production_kind) p_attribute_target.kind;
			p_attribute_target.turn_reset ();
			if (Raise_attribute_target_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_attribute_target))
			switch (kind)
			{
				case attribute_target.production_kind.g_attribute_target_1:
					// traverse syntax tree node associated with production
					// attribute-target: identifier

					if (Raise_attribute_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_target))
						Traverse (p_attribute_target.m_identifier);
					p_attribute_target.turn_inc ();
					Raise_attribute_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_target);
				break;
				case attribute_target.production_kind.g_attribute_target_2:
					// traverse syntax tree node associated with production
					// attribute-target: keyword

				break;
			}
			Raise_attribute_target_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_attribute_target);
			p_attribute_target.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-target
		//

		public void TraverseCommon (attribute_target p_attribute_target)
		{
			attribute_target.production_kind kind = (attribute_target.production_kind) p_attribute_target.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_attribute_target))
			switch (kind)
			{
				case attribute_target.production_kind.g_attribute_target_1:
					// traverse syntax tree node associated with production
					// attribute-target: identifier

						TraverseCommon (p_attribute_target.m_identifier);
				break;
				case attribute_target.production_kind.g_attribute_target_2:
					// traverse syntax tree node associated with production
					// attribute-target: keyword

						TraverseCommon (p_attribute_target.m_keyword);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_attribute_target);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attribute-target

		//
		// create syntax tree node associated with production
		// attribute-target: identifier

		//

		public attribute_target attribute_target_1 (identifier p_identifier)
		{
			attribute_target p_attribute_target_ref = new attribute_target(p_identifier);
			p_identifier.parent = p_attribute_target_ref;
			Raise_attribute_target_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_target.production_kind.g_attribute_target_1, p_attribute_target_ref);
			return p_attribute_target_ref;
		}

		//
		// create syntax tree node associated with production
		// attribute-target: keyword

		//

		public attribute_target attribute_target_2 (SyntaxTreeToken p_token)
		{
			attribute_target p_attribute_target_ref = new attribute_target(p_token);
			p_token.parent = p_attribute_target_ref;
			Raise_attribute_target_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_target.production_kind.g_attribute_target_2, p_attribute_target_ref);
			return p_attribute_target_ref;
		}
		#endregion
	};
}
