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
	// class associated with syntax rule attributes-optional
	//

	[DataContract]
	public class	attributes_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attributes-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attributes-optional
		{
			g_attributes_optional_1 = 1,	// %empty

			g_attributes_optional_2 = 2,	// attributes

		};
		#endregion
		#region production markers associated with the syntax rule attributes-optional

		// markers associated with production: attributes-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: attributes-optional -> attributes

		public enum production_marker_2 : ushort
		{
			m_attributes,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attributes-optional

		// Constructor declaration(s) associated with production(s) of syntax rule attributes-optional

		//
		// Constructor associated with the following production(s)
		// attributes-optional -> %empty

		//

		public attributes_optional () : base ((uint) ProductionID._attributes_optional_ID, (uint) production_kind.g_attributes_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// attributes-optional -> attributes

		//

		public attributes_optional (attributes p_attributes) : base ((uint) ProductionID._attributes_optional_ID, (uint) production_kind.g_attributes_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_attributes = p_attributes;
		}

		// Copy constructor

		public attributes_optional (attributes_optional p_attributes_optional) : base (p_attributes_optional.id, p_attributes_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attributes_optional.appInfo;
			switch ((production_kind) p_attributes_optional.kind)
			{
				case production_kind.g_attributes_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_attributes_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_attributes = (p_attributes_optional.m_attributes != null) ? new attributes (p_attributes_optional.m_attributes) : null) != null) m_attributes.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attributes_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attributes_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attributes-optional

		// Content changing function(s) associated with production(s) of syntax rule attributes-optional

		//
		// Content changing function associated with following production(s)
		// attributes-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_attributes_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// attributes-optional -> attributes

		//

		public void change(attributes p_attributes)
		{
			_init ();
			this.kind = (uint) production_kind.g_attributes_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_attributes = p_attributes;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attributes-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes != null) && m_attributes.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attributes-optional

		//
		// emit production tree node associated with any production of syntax rule attributes-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_attributes_optional_1:
					// emit syntax tree node associated with production
					// attributes-optional: %empty

				break;
				case production_kind.g_attributes_optional_2:
					// emit syntax tree node associated with production
					// attributes-optional: attributes

					s += m_attributes.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attributes-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "attributes_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_attributes_optional_1:
					// emit syntax tree node associated with production
					// attributes-optional: %empty

				break;
				case production_kind.g_attributes_optional_2:
					// emit syntax tree node associated with production
					// attributes-optional: attributes

					s += m_attributes.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attributes-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attributes-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			attributes_optional.production_kind kind = (attributes_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case attributes_optional.production_kind.g_attributes_optional_1:
					// traverse syntax tree node associated with production
					// attributes-optional: %empty

				break;
				case attributes_optional.production_kind.g_attributes_optional_2:
					// traverse syntax tree node associated with production
					// attributes-optional: attributes

						m_attributes.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes?.reparent (this);
		}

		//
		// initialize object associated with syntax rule attributes-optional
		//

		public void _init ()
		{
			m_attributes = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attributes-optional

		// counter of all nodes associated with syntax rule attributes-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attributes-optional
		[DataMember (Name = "m_attributes")] public attributes m_attributes { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attributes-optional

		// delegate function (callback) prototype associated with syntax rule attributes-optional
		public delegate bool attributes_optional_Callback (SyntaxTreeCallbackReason reason, attributes_optional.production_kind kind, attributes_optional p_attributes_optional);

		// event associated with syntax rule attributes-optional
		public event attributes_optional_Callback attributes_optional_Event;

		// event trigger associated with syntax rule attributes-optional
		public bool Raise_attributes_optional_Event (SyntaxTreeCallbackReason reason, attributes_optional.production_kind kind, attributes_optional p_attributes_optional)
		{
			bool? status = attributes_optional_Event?.Invoke (reason, kind, p_attributes_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attributes-optional
		//
		// traverse syntax tree node associated with any production of syntax rule attributes-optional
		//

		public void Traverse (attributes_optional p_attributes_optional)
		{
			if (p_attributes_optional.isLocked())
				return;
			p_attributes_optional.dolock();
			attributes_optional.production_kind kind = (attributes_optional.production_kind) p_attributes_optional.kind;
			p_attributes_optional.turn_reset ();
			if (Raise_attributes_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_attributes_optional))
			switch (kind)
			{
				case attributes_optional.production_kind.g_attributes_optional_1:
					// traverse syntax tree node associated with production
					// attributes-optional: %empty

				break;
				case attributes_optional.production_kind.g_attributes_optional_2:
					// traverse syntax tree node associated with production
					// attributes-optional: attributes

					if (Raise_attributes_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attributes_optional))
						Traverse (p_attributes_optional.m_attributes);
					p_attributes_optional.turn_inc ();
					Raise_attributes_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attributes_optional);
				break;
			}
			Raise_attributes_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_attributes_optional);
			p_attributes_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attributes-optional
		//

		public void TraverseCommon (attributes_optional p_attributes_optional)
		{
			attributes_optional.production_kind kind = (attributes_optional.production_kind) p_attributes_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_attributes_optional))
			switch (kind)
			{
				case attributes_optional.production_kind.g_attributes_optional_1:
					// traverse syntax tree node associated with production
					// attributes-optional: %empty

				break;
				case attributes_optional.production_kind.g_attributes_optional_2:
					// traverse syntax tree node associated with production
					// attributes-optional: attributes

						TraverseCommon (p_attributes_optional.m_attributes);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_attributes_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attributes-optional

		//
		// create syntax tree node associated with production
		// attributes-optional: %empty

		//

		public attributes_optional attributes_optional_1 ()
		{
			attributes_optional p_attributes_optional_ref = new attributes_optional();
			Raise_attributes_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attributes_optional.production_kind.g_attributes_optional_1, p_attributes_optional_ref);
			return p_attributes_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// attributes-optional: attributes

		//

		public attributes_optional attributes_optional_2 (attributes p_attributes)
		{
			attributes_optional p_attributes_optional_ref = new attributes_optional(p_attributes);
			p_attributes.parent = p_attributes_optional_ref;
			Raise_attributes_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attributes_optional.production_kind.g_attributes_optional_2, p_attributes_optional_ref);
			return p_attributes_optional_ref;
		}
		#endregion
	};
}
